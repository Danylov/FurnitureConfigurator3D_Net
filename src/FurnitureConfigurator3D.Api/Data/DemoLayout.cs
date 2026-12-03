using FurnitureConfigurator3D.Api.Data.Entities;

namespace FurnitureConfigurator3D.Api.Data;

// The initial state of the demo layout "Demo room" in one place. It is used twice:
//   - by AppDbContext.SeedData (HasData), so the first migration puts the demo layout into the database;
//   - by LayoutService.ResetDemoLayoutAsync, so the button "Reset demo layout" on the demo page
//     brings the room back to exactly this state after a tester moved its items.
// Every call creates new objects, because EF Core must not get the same entity instance twice.
public static class DemoLayout
{
    // Id of the demo layout.
    public const int LayoutId = 1;

    // The demo layout: a 6 × 5 m room. CreatedAt is a fixed value: DateTime.UtcNow would change the model,
    // and every new migration would update the seed.
    public static Layout CreateLayout()
    {
        return new Layout
        {
            Id = LayoutId,
            Name = "Demo room",
            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            RoomWidth = 6f,
            RoomDepth = 5f,
        };
    }

    // Items of the demo layout: a dining table in the middle, two oak chairs and a floor lamp; no rotation.
    public static PlacedItem[] CreateItems()
    {
        return
        [
            new PlacedItem { Id = 1, LayoutId = LayoutId, CatalogItemId = 3, X = 3f, Z = 2.5f, RotationY = 0f },
            new PlacedItem { Id = 2, LayoutId = LayoutId, CatalogItemId = 1, X = 1.5f, Z = 1.0f, RotationY = 0f },
            new PlacedItem { Id = 3, LayoutId = LayoutId, CatalogItemId = 1, X = 4.5f, Z = 4.0f, RotationY = 0f },
            new PlacedItem { Id = 4, LayoutId = LayoutId, CatalogItemId = 5, X = 0.5f, Z = 4.5f, RotationY = 0f },
        ];
    }
}
