namespace FurnitureConfigurator3D.Api.Services;

// Status of the result with which the service LayoutService (method MoveItemAsync) reports to the endpoint
// POST /api/layouts/{id}/items/{itemId}/move in LayoutEndpoints: whether the item was moved.
// The endpoint turns each value into an HTTP answer. Not a DTO: it never leaves the server.
// A missing layout or item is not a status: the service throws EntityNotFoundException, and GlobalExceptionHandler answers 404.
public enum MoveStatus
{
    // The item was moved (200).
    Ok,

    // The target point is outside the room (400 with the key Target).
    OutsideRoom,
}
