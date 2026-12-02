using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// Reports computed from the catalog and the layouts.
public interface IReportService
{
    // Returns the price statistics of every category (count, lowest, highest and average price), ordered by category name.
    Task<IReadOnlyList<PriceByCategoryDto>> PriceByCategoryAsync(CancellationToken cancellationToken = default);
}
