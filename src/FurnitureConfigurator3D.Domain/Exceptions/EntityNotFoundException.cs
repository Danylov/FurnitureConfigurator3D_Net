// Purpose: signals that an object with the requested id does not exist.
// Message: "{typeName} with id {id} was not found."
// Usage:
//   Logic: Scene.MoveObject (commit 8) throws it for an unknown MovableObject id.
//   Api: LayoutService.MoveItemAsync (commit 15) throws it for a missing layout or placed item;
//        GlobalExceptionHandler (commit 14) turns it into 404 Not Found.
//   Tests: ExceptionMessageTests, Scene tests (MoveObject_UnknownId_ThrowsEntityNotFound),
//          GlobalExceptionHandlerTests, Api move tests (MoveItem_UnknownLayout_Returns404ProblemJson).

namespace FurnitureConfigurator3D.Domain.Exceptions;

/// <summary>Thrown when an entity with the given id does not exist.</summary>
public sealed class EntityNotFoundException(string typeName, object id)
    : LayoutException($"{typeName} with id {id} was not found.");
