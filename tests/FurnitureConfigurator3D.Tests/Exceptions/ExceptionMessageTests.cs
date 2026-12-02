using FurnitureConfigurator3D.Domain.Exceptions;

namespace FurnitureConfigurator3D.Tests.Exceptions;

public sealed class ExceptionMessageTests
{
    // The message is built from the type name and the id: "Layout with id 7 already exists."
    [Fact]
    public void DuplicateEntityException_TypeNameAndId_HasExactMessage()
    {
        DuplicateEntityException exception = new("Layout", 7);

        Assert.Equal("Layout with id 7 already exists.", exception.Message);
    }

    // The message is built from the type name and the id: "Layout with id 7 was not found."
    [Fact]
    public void EntityNotFoundException_TypeNameAndId_HasExactMessage()
    {
        EntityNotFoundException exception = new("Layout", 7);

        Assert.Equal("Layout with id 7 was not found.", exception.Message);
    }
}
