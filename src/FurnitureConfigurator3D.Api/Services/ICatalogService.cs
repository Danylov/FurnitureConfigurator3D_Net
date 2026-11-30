using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// Read-only access to the furniture catalog.
public interface ICatalogService
{
    // Catalog items matching the optional filters, ordered by id.
    Task<IReadOnlyList<CatalogItemDto>> ListAsync(CatalogQuery query, CancellationToken cancellationToken = default);

    // One catalog item; null if there is no item with this id.
    Task<CatalogItemDto?> GetAsync(int id, CancellationToken cancellationToken = default);

    // All categories, ordered by id.
    Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken = default);

    // A category with its items; null if there is no category with this id.
    Task<CategoryDetailsDto?> GetCategoryAsync(int id, CancellationToken cancellationToken = default);

    // Where a catalog item is placed; null if there is no item with this id.
    Task<CatalogItemPlacementsDto?> GetPlacementsAsync(int id, CancellationToken cancellationToken = default);
}
