using FurnitureConfigurator3D.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureConfigurator3D.Api.Errors;

// Turns every exception that escapes an endpoint into a ProblemDetails answer (application/problem+json),
// so the client always gets a proper HTTP status and a JSON body instead of a broken response.
// It is called by the exception handler middleware: Program.cs registers it with AddExceptionHandler<...>()
// and puts app.UseExceptionHandler() first in the pipeline.
//   EntityNotFoundException       -> 404 "Resource not found"  (logged as Warning)
//   DuplicateEntityException      -> 409 "Conflict"            (logged as Warning)
//   ArgumentException and derived -> 400 "Invalid argument"    (logged as Warning)
//   any other exception           -> 500 "Unexpected error"    (logged as Error with the exception)
// For the first three Detail is the exception message; for 500 it is a fixed text,
// because the message of an unexpected exception may reveal internals and is not sent to the client.
// logger: writes the warnings and errors to the application log.
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    // Fixed Detail of a 500 answer.
    private const string UnexpectedErrorDetail = "An unexpected error occurred.";

    // Chooses the status and texts by the exception type, logs it and writes the ProblemDetails answer.
    // Returns true: the exception is handled, so the middleware does not rethrow it.
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        (int status, string title, string detail) = exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Resource not found", exception.Message),
            DuplicateEntityException => (StatusCodes.Status409Conflict, "Conflict", exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid argument", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error", UnexpectedErrorDetail),
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Path}", context.Request.Path);
        }
        else
        {
            logger.LogWarning("{Title} for {Path}: {Message}", title, context.Request.Path, exception.Message);
        }

        ProblemDetails problem = new()
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
        };

        context.Response.StatusCode = status;

        // application/problem+json is the standard content type of ProblemDetails (RFC 9457);
        // the shorter overload without contentType would write application/json.
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
