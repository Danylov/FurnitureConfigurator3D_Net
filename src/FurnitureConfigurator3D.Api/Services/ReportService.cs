using FurnitureConfigurator3D.Api.Data;
using FurnitureConfigurator3D.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FurnitureConfigurator3D.Api.Services;

// Builds reports with LINQ queries that EF Core translates to SQL, so the database does the counting.
public sealed class ReportService(AppDbContext db) : IReportService
{
    // Returns the price statistics of every category, ordered by category name.
    // The query joins categories with their catalog items (Join), groups the pairs by category name (GroupBy)
    // and computes Count, Min, Max and Average for each group; EF Core turns all of it into one SQL query
    // with JOIN and GROUP BY, so only one row per category comes back from the database.
    // The rows are mapped to the DTO in memory, where the average is rounded to two digits.
    public async Task<IReadOnlyList<PriceByCategoryDto>> PriceByCategoryAsync(CancellationToken cancellationToken = default)
    {
        var rows = await db.Categories
            .Join(db.CatalogItems, c => c.Id, i => i.CategoryId, (c, i) => new { c.Name, i.Price })
            .GroupBy(x => x.Name)
            .Select(g => new
            {
                CategoryName = g.Key,
                ItemCount = g.Count(),
                MinPrice = g.Min(x => x.Price),
                MaxPrice = g.Max(x => x.Price),
                AvgPrice = g.Average(x => x.Price),
            })
            .OrderBy(r => r.CategoryName)
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new PriceByCategoryDto(r.CategoryName, r.ItemCount, r.MinPrice, r.MaxPrice, Math.Round(r.AvgPrice, 2)))
            .ToList();
    }
}
