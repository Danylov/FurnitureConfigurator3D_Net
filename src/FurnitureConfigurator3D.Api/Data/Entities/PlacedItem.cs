// Placed item (table PlacedItems): one catalog product standing in one layout at a given point and angle.
// For example, the demo layout has two placed items that both refer to the catalog item "Oak chair".
// Moving an item (commit 15) changes only X, Z and RotationY.

namespace FurnitureConfigurator3D.Api.Data.Entities;

// Not sealed: lazy loading needs EF Core to create a proxy subclass of every entity class
// (the proxy overrides the virtual navigations and loads them on first access).
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class PlacedItem
{
    // Primary key.
    public int Id { get; init; }

    // Foreign key to the layout.
    public int LayoutId { get; init; }

    // Back navigation: the layout (room) this item stands in.
    public virtual Layout Layout { get; init; } = null!;

    // Foreign key to the catalog item.
    public int CatalogItemId { get; init; }

    // The product that is placed (navigation; the other side is CatalogItem.PlacedItems).
    public virtual CatalogItem CatalogItem { get; init; } = null!;

    // Position on the floor along X, in meters: the center of the item's base.
    public float X { get; set; }

    // Position on the floor along Z, in meters: the center of the item's base.
    public float Z { get; set; }

    // Rotation around the vertical Y axis, in radians (the API shows it in degrees).
    public float RotationY { get; set; }
}
