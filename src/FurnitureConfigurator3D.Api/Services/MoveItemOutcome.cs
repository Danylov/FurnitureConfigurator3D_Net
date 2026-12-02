using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// The result with which the service LayoutService (method MoveItemAsync) reports to the endpoint
// POST /api/layouts/{id}/items/{itemId}/move in LayoutEndpoints: the status and, only when it is Ok, the move result.
// Not a DTO: it never leaves the server; the endpoint sends the client only MoveResultDto or an error.
public sealed record MoveItemOutcome(
    // What happened.
    MoveStatus Status,

    // Where the item ended up when Status is Ok; null otherwise.
    MoveResultDto? Result = null);
