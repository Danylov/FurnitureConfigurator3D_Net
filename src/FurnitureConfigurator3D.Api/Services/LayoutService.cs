using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FurnitureConfigurator3D.Api.Services;

// Works with layouts in the database. Angles are stored in radians (PlacedItem.RotationY)
// and given to the client in degrees; the conversion is done here.
public sealed class LayoutService(AppDbContext db) : ILayoutService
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
            .Select(p => new PlacedItemDto(
                p.Id, p.CatalogItemId, p.CatalogItem.Name, p.CatalogItem.Kind, p.X, p.Z, ToDegrees(p.RotationY)))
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

    // Converts an angle from radians (database) to degrees (API).
    private static float ToDegrees(float radians)
    {
        return radians * 180f / MathF.PI;
    }
}
