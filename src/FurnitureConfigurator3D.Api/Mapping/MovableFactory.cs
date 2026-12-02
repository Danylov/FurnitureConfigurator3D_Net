using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;

namespace FurnitureConfigurator3D.Api.Mapping;

// Turns a database item into an object of its type (Chair, Table or Lamp). The placement gives the id, the position and the angle (PlacedItem);
// its product gives the kind and the size (PlacedItem.CatalogItem).
public sealed class MovableFactory : IMovableFactory
{
    // Creates Chair, Table or Lamp by CatalogItem.Kind: id = PlacedItem.Id (Scene finds the object by it),
    // position = (X, 0, Z) on the floor, size = (Width, Height, Depth) along X, Y, Z; then applies the stored angle.
    // Throws InvalidOperationException for an unknown kind.
    public MovableObject Create(PlacedItem item)
    {
        CatalogItem product = item.CatalogItem;
        Vec3 position = new(item.X, 0f, item.Z);
        Vec3 size = new(product.Width, product.Height, product.Depth);

        MovableObject obj = product.Kind switch
        {
            "chair" => new Chair(item.Id, position, size),
            "table" => new Table(item.Id, position, size),
            "lamp" => new Lamp(item.Id, position, size),
            _ => throw new InvalidOperationException($"Unknown catalog item kind '{product.Kind}'."),
        };

        obj.Rotate(item.RotationY);
        return obj;
    }
}
