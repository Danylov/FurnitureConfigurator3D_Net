using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Api.Dtos;
using FurnitureConfigurator3D.Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FurnitureConfigurator3D.Api.Services;

// Works with layouts and their placed items in the database. Angles are stored in radians (PlacedItem.RotationY)
// and given to / taken from the client in degrees; the conversion is done here.
// options: the "Layout" configuration section (Options pattern), e.g. the maximum number of items per layout.
public sealed class LayoutService(AppDbContext db, IOptions<LayoutOptions> options) : ILayoutService
{
    // Returns all layouts ordered by id; ItemCount is counted by the database in the projection (no items are loaded).
    public async Task<IReadOnlyList<LayoutDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await db.Layouts
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .Select(l => new LayoutDto(l.Id, l.Name, l.CreatedAt, l.RoomWidth, l.RoomDepth, l.Items.Count))
            .ToListAsync(cancellationToken);
    }

    // Returns one layout (room size) with all items placed in it, ordered by id; null if there is no layout.
    // For each item: where it stands in the room (X, Z on the floor) and how it is turned (angle in degrees),
    // plus its product name and kind from the catalog.
    // Items and their catalog items are loaded together with the layout (Include + ThenInclude, eager loading).
    public async Task<LayoutDetailsDto?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        Layout? layout = await db.Layouts
            .AsNoTracking()
            .Include(l => l.Items)
            .ThenInclude(p => p.CatalogItem)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (layout is null)
        {
            return null;
        }

        List<PlacedItemDto> items = layout.Items
            .OrderBy(p => p.Id)
            .Select(p => ToDto(p, p.CatalogItem))
            .ToList();

        return new LayoutDetailsDto(layout.Id, layout.Name, layout.CreatedAt, layout.RoomWidth, layout.RoomDepth, items);
    }

    // Creates an empty layout with the current UTC time and returns it (ItemCount is 0).
    public async Task<LayoutDto> CreateAsync(CreateLayoutRequest request, CancellationToken cancellationToken = default)
    {
        Layout layout = new()
        {
            Name = request.Name,
            CreatedAt = DateTime.UtcNow,
            RoomWidth = request.RoomWidth,
            RoomDepth = request.RoomDepth,
        };

        db.Layouts.Add(layout);
        await db.SaveChangesAsync(cancellationToken);

        return new LayoutDto(layout.Id, layout.Name, layout.CreatedAt, layout.RoomWidth, layout.RoomDepth, 0);
    }

    // Deletes a layout and its items; false if there is no layout with this id.
    // The items are loaded with the layout, so EF Core deletes them itself: MySQL would also do it by the
    // ON DELETE CASCADE foreign key, but the InMemory database (tests) has no foreign keys.
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Layout? layout = await db.Layouts
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (layout is null)
        {
            return false;
        }

        db.Layouts.Remove(layout);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Places a catalog item in a layout at (X, Z) with the given angle. Checks, in this order: the layout exists,
    // the catalog item exists, the point is inside the room, the layout is not full (the items are counted by
    // the database with CountAsync, not loaded). Returns Ok with the new item or the reason it was not added.
    public async Task<AddItemOutcome> AddItemAsync(int layoutId, AddPlacedItemRequest request, CancellationToken cancellationToken = default)
    {
        Layout? layout = await db.Layouts
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == layoutId, cancellationToken);
        if (layout is null)
        {
            return new AddItemOutcome(AddItemStatus.LayoutNotFound);
        }

        CatalogItem? catalogItem = await db.CatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.CatalogItemId, cancellationToken);
        if (catalogItem is null)
        {
            return new AddItemOutcome(AddItemStatus.CatalogItemNotFound);
        }

        if (IsOutsideRoom(layout, request.X, request.Z))
        {
            return new AddItemOutcome(AddItemStatus.OutsideRoom);
        }

        int itemCount = await db.PlacedItems.CountAsync(p => p.LayoutId == layoutId, cancellationToken);
        if (itemCount >= options.Value.MaxItemsPerLayout)
        {
            return new AddItemOutcome(AddItemStatus.LimitReached);
        }

        PlacedItem item = new()
        {
            LayoutId = layoutId,
            CatalogItemId = catalogItem.Id,
            X = request.X,
            Z = request.Z,
            RotationY = ToRadians(request.RotationYDegrees),
        };

        db.PlacedItems.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        return new AddItemOutcome(AddItemStatus.Ok, ToDto(item, catalogItem));
    }

    // Removes the item with this id from this layout; false if the layout has no such item
    // (an item of another layout is not removed).
    public async Task<bool> RemoveItemAsync(int layoutId, int itemId, CancellationToken cancellationToken = default)
    {
        PlacedItem? item = await db.PlacedItems
            .FirstOrDefaultAsync(p => p.Id == itemId && p.LayoutId == layoutId, cancellationToken);

        if (item is null)
        {
            return false;
        }

        db.PlacedItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Returns a placed item with the room it stands in; null if there is no item with this id.
    // Goes from the item to its room through the back navigation PlacedItem.Layout.
    // The DTO needs data from three tables: the item (PlacedItems), its room (Layouts: name, size) and its product
    // (CatalogItems: name, kind). Both navigations are loaded in the same SQL query with Include (eager loading);
    // without Include they would stay null and reading item.Layout.Name would throw.
    public async Task<PlacedItemLocationDto?> GetItemAsync(int itemId, CancellationToken cancellationToken = default)
    {
        PlacedItem? item = await db.PlacedItems
            .AsNoTracking()
            .Include(p => p.Layout)
            .Include(p => p.CatalogItem)
            .FirstOrDefaultAsync(p => p.Id == itemId, cancellationToken);

        if (item is null)
        {
            return null;
        }

        return new PlacedItemLocationDto(
            ToDto(item, item.CatalogItem), item.LayoutId, item.Layout.Name, item.Layout.RoomWidth, item.Layout.RoomDepth);
    }

    // Whether the point (x, z) is outside the room of the layout; the room spans 0..RoomWidth and 0..RoomDepth.
    private static bool IsOutsideRoom(Layout layout, float x, float z)
    {
        return x < 0f || x > layout.RoomWidth || z < 0f || z > layout.RoomDepth;
    }

    // Builds the API view of a placed item: its own position and angle (in degrees) plus the product name and kind.
    private static PlacedItemDto ToDto(PlacedItem item, CatalogItem catalogItem)
    {
        return new PlacedItemDto(
            item.Id, item.CatalogItemId, catalogItem.Name, catalogItem.Kind, item.X, item.Z, ToDegrees(item.RotationY));
    }

    // Converts an angle from radians (database) to degrees (API).
    private static float ToDegrees(float radians)
    {
        return radians * 180f / MathF.PI;
    }

    // Converts an angle from degrees (API) to radians (database).
    private static float ToRadians(float degrees)
    {
        return degrees * MathF.PI / 180f;
    }
}
