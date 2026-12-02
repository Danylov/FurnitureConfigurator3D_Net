using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Domain.Objects;

namespace FurnitureConfigurator3D.Api.Mapping;

// Creates an object of the item's type (Chair, Table or Lamp) for an item stored in the database,
// so that LayoutService can put the layout's items into a Scene.
public interface IMovableFactory
{
    // Creates an instance of the item's type (Chair, Table or Lamp) for Scene.
    // The type and the size come from item.CatalogItem, so it must be loaded from the database (Include).
    MovableObject Create(PlacedItem item);
}
