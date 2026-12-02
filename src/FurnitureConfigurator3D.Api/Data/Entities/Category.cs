// Category of the furniture catalog (table Categories): Chairs, Tables or Lamps.
// It groups catalog items; the catalog can be filtered by category and the price report (commit 16) groups prices by it.

namespace FurnitureConfigurator3D.Api.Data.Entities;

// Not sealed: lazy loading needs EF Core to create a proxy subclass of every entity class
// (the proxy overrides the virtual navigations and loads them on first access).
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class Category
{
    // Primary key.
    public int Id { get; init; }

    // Category name, e.g. "Chairs"; required, up to 60 characters, unique.
    public string Name { get; init; } = string.Empty;

    // Catalog items of this category (navigation; the other side is CatalogItem.Category).
    public virtual List<CatalogItem> Items { get; init; } = [];
}
