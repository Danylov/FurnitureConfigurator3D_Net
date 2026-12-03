using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Api.Dtos;
using FurnitureConfigurator3D.Api.Mapping;
using FurnitureConfigurator3D.Api.Options;
using FurnitureConfigurator3D.Domain.Exceptions;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Scenes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FurnitureConfigurator3D.Api.Services;

// Works with layouts and their placed items in the database. Angles are stored in radians (PlacedItem.RotationY)
// and given to / taken from the client in degrees; the conversion is done here.
// options: the "Layout" configuration section (Options pattern), e.g. the maximum number of items per layout.
// factory: creates an object of each item's type (Chair, Table or Lamp) when an item is moved.
public sealed class LayoutService(AppDbContext db, IOptions<LayoutOptions> options, IMovableFactory factory) : ILayoutService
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
        // Eager loading: the answer always lists every item with its product name, so the items and their products
        // are loaded together with the layout in one query (Include + ThenInclude) instead of one query per item.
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
    // The items are loaded before the delete, so EF Core deletes them itself: MySQL would also do it by the
    // ON DELETE CASCADE foreign key, but the InMemory database (tests) has no foreign keys.
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Layout? layout = await db.Layouts.FindAsync([id], cancellationToken);

        if (layout is null)
        {
            return false;
        }

        // Explicit loading: the items are needed only when the layout was found, so they are not loaded together
        // with it (as Include would do) but later, by an explicit call, after the check above. For a missing layout
        // nothing more is loaded at all.
        await db.Entry(layout).Collection(l => l.Items).LoadAsync(cancellationToken);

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

        // The requested point must be inside the room; otherwise the request is refused (400) and nothing is added.
        // Only the center is checked here: a new item is not corrected, it may be fixed by its first move.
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
    // (CatalogItems: name, kind).
    public async Task<PlacedItemLocationDto?> GetItemAsync(int itemId, CancellationToken cancellationToken = default)
    {
        // Lazy loading: only the item itself is loaded here (no Include). Its room (item.Layout) and its product
        // (item.CatalogItem) are loaded by EF Core automatically on the first access to them below.
        // Why here: for ONE object this is the simplest code, and two small extra queries are acceptable.
        // Limitations, accepted on purpose to show the technique:
        //   - each lazy load is a SYNCHRONOUS database query (EF Core cannot load lazily asynchronously),
        //     so it blocks the thread inside this async method - the only synchronous database access in the project;
        //   - for lists it must not be used: every element would send its own query (the N+1 problem);
        //   - it works only for tracked entities, so there is no AsNoTracking here (FindAsync tracks the item).
        // Rider warns that the navigations are not loaded by this query; that is intended: lazy loading loads them.
        // ReSharper disable once EntityFramework.NPlusOne.IncompleteDataQuery
        PlacedItem? item = await db.PlacedItems.FindAsync([itemId], cancellationToken);

        if (item is null)
        {
            return null;
        }

        // The first access to item.CatalogItem and item.Layout sends the two lazy-loading queries.
        // ReSharper disable EntityFramework.NPlusOne.IncompleteDataUsage
        return new PlacedItemLocationDto(
            ToDto(item, item.CatalogItem), item.LayoutId, item.Layout.Name, item.Layout.RoomWidth, item.Layout.RoomDepth);
        // ReSharper restore EntityFramework.NPlusOne.IncompleteDataUsage
    }

    // Moves an item to the requested point, corrects its position if needed (the rules are listed in ILayoutService)
    // and saves the result. Steps:
    // 1. Loads the layout with its items and their products in one query (Include + ThenInclude, eager loading);
    //    a missing layout or item throws EntityNotFoundException, which GlobalExceptionHandler turns into 404.
    // 2. A target outside the room is refused with OutsideRoom (400).
    // 3. Builds a Scene of the room (size and snap threshold from the options) with an object of its type
    //    (Chair, Table or Lamp) for every item.
    // 4. Scene.MoveObject moves the item and applies the rules: wall, other items, room bounds.
    // 5. Writes only the final X, Z and RotationY of the moved item back to the database (the entity is tracked,
    //    so SaveChangesAsync updates its row); the Scene is not needed after that.
    // 6. Returns the result with the angle in degrees.
    public async Task<MoveItemOutcome> MoveItemAsync(int layoutId, int itemId, MoveItemRequest request, CancellationToken cancellationToken = default)
    {
        // Eager loading: building the Scene needs every item of the room with its product (kind and size),
        // so all of them are loaded together with the layout in one query (Include + ThenInclude).
        Layout layout = await db.Layouts
            .Include(l => l.Items)
            .ThenInclude(p => p.CatalogItem)
            .FirstOrDefaultAsync(l => l.Id == layoutId, cancellationToken)
            ?? throw new EntityNotFoundException("Layout", layoutId);

        PlacedItem item = layout.Items.FirstOrDefault(p => p.Id == itemId)
            ?? throw new EntityNotFoundException("PlacedItem", itemId);

        // The requested point (not the item) is checked before anything is built. If its center is outside the room,
        // the request is refused (400) as a clear input error: the item stays where it was and nothing is saved.
        // If the center is inside but part of the item sticks out of a wall, the request is accepted and
        // the Scene moves the item back inside (KeepInsideRoom).
        if (IsOutsideRoom(layout, request.X, request.Z))
        {
            return new MoveItemOutcome(MoveStatus.OutsideRoom);
        }

        Scene scene = new(layout.RoomWidth, layout.RoomDepth, options.Value.SnapThreshold);
        foreach (PlacedItem placed in layout.Items)
        {
            scene.AddObject(factory.Create(placed));
        }

        MoveOutcome outcome = scene.MoveObject(itemId, new Vec3(request.X, 0f, request.Z));

        item.X = outcome.FinalPosition.X;
        item.Z = outcome.FinalPosition.Z;
        item.RotationY = outcome.FinalRotationY;
        await db.SaveChangesAsync(cancellationToken);

        return new MoveItemOutcome(
            MoveStatus.Ok,
            new MoveResultDto(itemId, item.X, item.Z, ToDegrees(item.RotationY), outcome.Snapped, outcome.PushedByCollision));
    }

    // Brings the demo layout back to its initial state (DemoLayout), so a tester can repeat the checks from the page
    // without any console commands. Other layouts are not touched.
    //   - if the demo layout was deleted, it is created again;
    //   - items added to it are removed;
    //   - its four items get back their initial positions and angles; a deleted one is added again with its old id.
    // Returns the demo layout as GET /api/layouts/{id} does.
    public async Task<LayoutDetailsDto> ResetDemoLayoutAsync(CancellationToken cancellationToken = default)
    {
        // Eager loading: all items of the demo layout are needed to compare them with the initial ones.
        Layout? layout = await db.Layouts
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == DemoLayout.LayoutId, cancellationToken);

        if (layout is null)
        {
            db.Layouts.Add(DemoLayout.CreateLayout());
        }

        PlacedItem[] initialItems = DemoLayout.CreateItems();
        List<PlacedItem> currentItems = layout?.Items.ToList() ?? [];

        foreach (PlacedItem extra in currentItems.Where(c => initialItems.All(i => i.Id != c.Id)))
        {
            db.PlacedItems.Remove(extra);
        }

        foreach (PlacedItem initial in initialItems)
        {
            PlacedItem? current = currentItems.FirstOrDefault(c => c.Id == initial.Id);
            if (current is null)
            {
                db.PlacedItems.Add(initial);
            }
            else
            {
                current.X = initial.X;
                current.Z = initial.Z;
                current.RotationY = initial.RotationY;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        return (await GetAsync(DemoLayout.LayoutId, cancellationToken))!;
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
