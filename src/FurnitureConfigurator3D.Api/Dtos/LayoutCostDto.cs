// The properties are read by the JSON serializer when the API returns this record, which Rider does not see.
// ReSharper disable NotAccessedPositionalProperty.Global

namespace FurnitureConfigurator3D.Api.Dtos;

// One row of the layout cost report as returned by the API (a data transfer object): the cost of one layout.
// It gives the client only the fields it needs (the item count as int instead of the view's long)
// and keeps the API format independent of the keyless entity LayoutCostRow (the SQL view v_layout_cost).
public sealed record LayoutCostDto(
    // Id of the layout.
    int LayoutId,

    // Name of the layout, e.g. "Demo room".
    string LayoutName,

    // Number of items placed in the layout.
    int ItemCount,

    // Sum of the prices of all placed items; 0 for an empty layout.
    decimal TotalCost);
