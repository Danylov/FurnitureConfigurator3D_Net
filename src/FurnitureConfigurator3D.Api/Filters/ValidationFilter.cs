using System.ComponentModel.DataAnnotations;

namespace FurnitureConfigurator3D.Api.Filters;

// Endpoint filter that checks the request body of type T by its DataAnnotations attributes
// ([Required], [StringLength], [Range], ...) before the handler runs. One generic filter serves every request type:
// it is attached to an endpoint with .AddEndpointFilter<ValidationFilter<CreateLayoutRequest>>() and so on.
// On a missing body or invalid data it answers 400 ValidationProblem (problem+json with an "errors" dictionary)
// and the handler is not called.
public sealed class ValidationFilter<T> : IEndpointFilter
    // class: the request is a record, and a missing body arrives as null.
    where T : class
{
    // Finds the argument of type T among the handler arguments, validates it and either stops with 400
    // or passes the request on to the handler (next).
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        T? argument = context.Arguments.OfType<T>().FirstOrDefault();
        if (argument is null)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["body"] = ["Request body is required."],
            });
        }

        List<ValidationResult> results = [];
        // The async overload does not block a thread if a validation attribute validates asynchronously;
        // it gets the request-abort token like every other async call in the project.
        bool isValid = await Validator.TryValidateObjectAsync(
            argument, new ValidationContext(argument), results, validateAllProperties: true, context.HttpContext.RequestAborted);
        if (isValid)
        {
            return await next(context);
        }
        
        // Errors grouped by property name: { "Name": [...], "RoomWidth": [...] }.
        Dictionary<string, string[]> errors = results
            .SelectMany(r => r.MemberNames.Select(member => (Member: member, Message: r.ErrorMessage ?? string.Empty)))
            .GroupBy(e => e.Member)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());
        
        return Results.ValidationProblem(errors);
        
    }
}
