using FurnitureConfigurator3D.Api.Data.Entities;
using FurnitureConfigurator3D.Api.Mapping;
using FurnitureConfigurator3D.Domain.Geometry;
using FurnitureConfigurator3D.Domain.Objects;
using FurnitureConfigurator3D.Tests.Helpers;

namespace FurnitureConfigurator3D.Tests.Mapping;

// Unit tests of MovableFactory: how a database item (PlacedItem with its CatalogItem) becomes an object of its type (Chair, Table or Lamp).
// The entities are built in memory; no database is needed.
public sealed class MovableFactoryTests
{
    // The factory under test.
    private readonly MovableFactory _factory = new();

    // The kind of the catalog item decides the class: chair -> Chair, table -> Table, lamp -> Lamp.
    [Theory]
    [InlineData("chair", "Chair")]
    [InlineData("table", "Table")]
    [InlineData("lamp", "Lamp")]
    public void Create_Kind_ReturnsMatchingType(string kind, string expectedTypeName)
    {
        MovableObject obj = _factory.Create(CreateItem(kind));

        Assert.Equal(expectedTypeName, obj.TypeName);
    }

    // The size comes from the catalog item: Width along X, Height along Y, Depth along Z.
    [Fact]
    public void Create_Item_TakesSizeFromCatalog()
    {
        MovableObject obj = _factory.Create(CreateItem("table"));

        VectorAssert.Equal(new Vec3(1.6f, 0.75f, 0.9f), obj.Size);
    }

    // The object stands on the floor: its position is (X, 0, Z) of the placed item.
    [Fact]
    public void Create_Item_PutsObjectOnFloor()
    {
        MovableObject obj = _factory.Create(CreateItem("table"));

        VectorAssert.Equal(new Vec3(3f, 0f, 2.5f), obj.Position);
    }

    // The stored angle of the placed item (radians) is applied to the object.
    [Fact]
    public void Create_Item_AppliesRotation()
    {
        MovableObject obj = _factory.Create(CreateItem("table"));

        Assert.Equal(0.5f, obj.RotationY, 1e-4f);
    }

    // A kind the factory does not know is rejected with InvalidOperationException.
    [Fact]
    public void Create_UnknownKind_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _factory.Create(CreateItem("sofa")));
    }

    // Builds a placed item at (3, 2.5) turned by 0.5 rad, whose product is 1.6 × 0.9 m and 0.75 m high.
    private static PlacedItem CreateItem(string kind)
    {
        return new PlacedItem
        {
            Id = 7,
            X = 3f,
            Z = 2.5f,
            RotationY = 0.5f,
            CatalogItem = new CatalogItem { Kind = kind, Width = 1.6f, Height = 0.75f, Depth = 0.9f },
        };
    }
}
