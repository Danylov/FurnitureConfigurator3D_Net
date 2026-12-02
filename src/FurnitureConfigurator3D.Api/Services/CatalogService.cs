using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FurnitureConfigurator3D.Api.Services;

// Reads the catalog from the database. All queries use AsNoTracking: the data is only read, not changed.
public sealed class CatalogService(AppDbContext db) : ICatalogService
{
    // Returns the catalog items (products) that match all filters set in query: category, price range and
    // text in the name; with no filters it returns the whole catalog. Ordered by id.
    // Each filter is added to the database query only when it is set; the category name is read through
    // i.Category in the projection.
    public async Task<IReadOnlyList<CatalogItemDto>> ListAsync(CatalogQuery query, CancellationToken cancellationToken = default)
    {
        var items = db.CatalogItems.AsNoTracking();

        if (query.CategoryId is not null)
        {
            items = items.Where(i => i.CategoryId == query.CategoryId);
        }

        if (query.MinPrice is not null)
        {
            items = items.Where(i => i.Price >= query.MinPrice);
        }

        if (query.MaxPrice is not null)
        {
            items = items.Where(i => i.Price <= query.MaxPrice);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            items = items.Where(i => EF.Functions.Like(i.Name, $"%{query.Search}%"));
        }

        return await items
            .OrderBy(i => i.Id)
            .Select(i => new CatalogItemDto(
                i.Id, i.Name, i.CategoryId, i.Category.Name, i.Price, i.Width, i.Depth, i.Height, i.Kind))
            .ToListAsync(cancellationToken);
    }

    // Returns one catalog item (projected to the DTO); null if there is no item with this id.
    public async Task<CatalogItemDto?> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.CatalogItems
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new CatalogItemDto(
                i.Id, i.Name, i.CategoryId, i.Category.Name, i.Price, i.Width, i.Depth, i.Height, i.Kind))
            .FirstOrDefaultAsync(cancellationToken);
    }

    // Returns all categories (id and name), ordered by id.
    public async Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);
    }

    // Returns one category with all its catalog items (ordered by id); null if there is no category with this id.
    // Goes from the category to its items through the navigation Category.Items (loaded with Include).
    public async Task<CategoryDetailsDto?> GetCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        // Eager loading: the answer always lists every item of the category, so the items are loaded together
        // with the category in one query (Include) instead of being asked for afterwards.
        var category = await db.Categories
            .AsNoTracking()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category is null)
        {
            return null;
        }

        var items = category.Items
            .OrderBy(i => i.Id)
            .Select(i => new CatalogItemDto(
                i.Id, i.Name, i.CategoryId, category.Name, i.Price, i.Width, i.Depth, i.Height, i.Kind))
            .ToList();

        return new CategoryDetailsDto(category.Id, category.Name, items);
    }

    // Returns where a catalog item is placed: every placement with its layout name and position (ordered by id);
    // an empty list if the item is not placed anywhere, null if there is no catalog item with this id.
    // Goes from the item to its placements (CatalogItem.PlacedItems) and on to their rooms (PlacedItem.Layout).
    public async Task<CatalogItemPlacementsDto?> GetPlacementsAsync(int id, CancellationToken cancellationToken = default)
    {
        // Eager loading: the answer always needs every placement and the name of its layout, so both levels
        // (PlacedItems, then their Layout) are loaded together with the catalog item in one query (Include + ThenInclude).
        var item = await db.CatalogItems
            .AsNoTracking()
            .Include(i => i.PlacedItems)
            .ThenInclude(p => p.Layout)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (item is null)
        {
            return null;
        }

        var placements = item.PlacedItems
            .OrderBy(p => p.Id)
            .Select(p => new PlacementDto(p.Id, p.LayoutId, p.Layout.Name, p.X, p.Z))
            .ToList();

        return new CatalogItemPlacementsDto(item.Id, item.Name, placements);
    }
}
