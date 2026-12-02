using FurnitureConfigurator3D.Api.Errors;
using FurnitureConfigurator3D.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FurnitureConfigurator3D.Tests.Errors;

// Unit tests of GlobalExceptionHandler without starting the application: the handler gets a hand-made
// DefaultHttpContext whose response body is a MemoryStream, so the written answer can be read back.
// RequestServices is an empty service provider (WriteAsJsonAsync looks for JSON options there and uses the defaults);
// NullLogger swallows the log messages.
public sealed class GlobalExceptionHandlerTests
{
    // The handler under test.
    private readonly GlobalExceptionHandler _handler = new(NullLogger<GlobalExceptionHandler>.Instance);

    // EntityNotFoundException becomes 404, and the handler reports the exception as handled.
    [Fact]
    public async Task TryHandleAsync_EntityNotFound_Returns404AndTrue()
    {
        DefaultHttpContext context = CreateContext();

        bool handled = await _handler.TryHandleAsync(context, new EntityNotFoundException("Layout", 7), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
    }

    // DuplicateEntityException becomes 409.
    [Fact]
    public async Task TryHandleAsync_DuplicateEntity_Returns409()
    {
        DefaultHttpContext context = CreateContext();

        await _handler.TryHandleAsync(context, new DuplicateEntityException("MovableObject", 1), CancellationToken.None);

        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
    }

    // ArgumentException becomes 400.
    [Fact]
    public async Task TryHandleAsync_ArgumentException_Returns400()
    {
        DefaultHttpContext context = CreateContext();

        await _handler.TryHandleAsync(context, new ArgumentException("Bad value."), CancellationToken.None);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
    }

    // Any other exception becomes 500, and its message ("secret") is not sent to the client.
    [Fact]
    public async Task TryHandleAsync_OtherException_Returns500WithoutMessage()
    {
        DefaultHttpContext context = CreateContext();

        await _handler.TryHandleAsync(context, new Exception("secret"), CancellationToken.None);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.DoesNotContain("secret", await ReadBodyAsync(context));
    }

    // Builds a request context with a readable response body and an empty service provider.
    private static DefaultHttpContext CreateContext()
    {
        // Request and Response have no setters; the nested initializers set properties of the existing objects.
        return new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().BuildServiceProvider(),
            Request = { Path = "/test" },
            Response = { Body = new MemoryStream() },
        };
    }

    // Reads what the handler wrote to the response body.
    private static async Task<string> ReadBodyAsync(DefaultHttpContext context)
    {
        context.Response.Body.Position = 0;
        using StreamReader reader = new(context.Response.Body);
        return await reader.ReadToEndAsync();
    }
}
