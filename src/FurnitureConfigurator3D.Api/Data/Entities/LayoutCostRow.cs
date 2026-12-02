// One row of the report "what the furnishing of each room costs", e.g. "Demo room: 4 items, 457.80".
//
// How the report works:
//   - v_layout_cost is a SQL view: a query saved in MySQL that looks like a table. It joins rooms, their placed items
//     and catalog prices and counts the items and sums the prices per room. It stores no data: MySQL runs the query
//     again on every read. The view is created by the migration AddLayoutCostView (EF Core cannot describe views,
//     so its SQL is written in the migration by hand).
//   - This class describes one row of the view, so EF Core can read the rows as C# objects. It is keyless
//     (HasNoKey + ToView in AppDbContext): EF only reads it and never inserts, updates or tracks it.
//   - ReportService.LayoutCostAsync reads the rows and GET /api/reports/layout-cost returns them as LayoutCostDto.
//
// Why a view and not LINQ: the price report (ReportService.PriceByCategoryAsync) is written in LINQ and translated
// to SQL by EF Core; this report shows the other way, where the calculation is written in SQL and lives in the database.
// A view suits a calculation needed in several places, also outside the application; its drawbacks: the SQL is outside
// C#, is not checked by the compiler, changes only by a new migration and the InMemory test database has no views,
// so this report works only with MySQL.

namespace FurnitureConfigurator3D.Api.Data.Entities;

// Not sealed: with lazy loading turned on, EF Core requires every entity class to be unsealed so it can create
// a proxy subclass; this one has no navigations to load, but the rule applies to all entity classes of the model.
public class LayoutCostRow
{
    // Id of the layout.
    public int LayoutId { get; init; }

    // Name of the layout.
    // The length comes from Layouts.Name (varchar(100)) through the view; EF creates no column for a view entity.
    // ReSharper disable once EntityFramework.ModelValidation.UnlimitedStringLength
    public string LayoutName { get; init; } = string.Empty;

    // Number of items placed in the layout; COUNT in MySQL returns BIGINT, hence long.
    public long ItemCount { get; init; }

    // Sum of the prices of all placed items; 0 for an empty layout.
    public decimal TotalCost { get; init; }
}
