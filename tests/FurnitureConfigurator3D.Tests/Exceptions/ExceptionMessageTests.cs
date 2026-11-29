using FurnitureConfigurator3D.Core.Exceptions;

namespace FurnitureConfigurator3D.Tests.Exceptions;

public sealed class ExceptionMessageTests
{
    [Fact]
    public void DuplicateEntityException_TypeNameAndId_HasExactMessage()
    {
        DuplicateEntityException exception = new("Layout", 7);

        Assert.Equal("Layout with id 7 already exists.", exception.Message);
    }

    [Fact]
    public void EntityNotFoundException_TypeNameAndId_HasExactMessage()
    {
        EntityNotFoundException exception = new("Layout", 7);

        Assert.Equal("Layout with id 7 was not found.", exception.Message);
    }
}
