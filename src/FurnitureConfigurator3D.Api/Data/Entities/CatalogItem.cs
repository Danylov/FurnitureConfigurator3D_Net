// Catalog item (table CatalogItems): a product that can be put into a room, e.g. "Oak chair, 49.90, 0.45 × 0.45 × 0.9 m".
// One product can be placed many times and in different layouts; each placement is a separate PlacedItem.
// Its sizes and Kind are used to create an object of its type (Chair, Table or Lamp) when an item is moved.

namespace FurnitureConfigurator3D.Api.Data.Entities;

// Not sealed: lazy loading needs EF Core to create a proxy subclass of every entity class
// (the proxy overrides the virtual navigations and loads them on first access).
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class CatalogItem
{
    // Primary key.
    public int Id { get; init; }

    // Product name, e.g. "Oak chair"; required, up to 100 characters.
    public string Name { get; init; } = string.Empty;

    // Foreign key to the category.
    public int CategoryId { get; init; }

    // The category this product belongs to (navigation; the other side is Category.Items).
    public virtual Category Category { get; init; } = null!;

    // Price; stored as DECIMAL(10, 2).
    public decimal Price { get; init; }

    // Size along X, in meters.
    public float Width { get; init; }

    // Size along Z, in meters.
    public float Depth { get; init; }

    // Size along Y (height above the floor), in meters.
    public float Height { get; init; }

    // Kind of furniture: chair, table or lamp; decides which object type is created (Chair, Table, Lamp).
    public string Kind { get; init; } = string.Empty;

    // Back navigation: every placement of this catalog item in all layouts.
    public virtual List<PlacedItem> PlacedItems { get; init; } = [];
}
