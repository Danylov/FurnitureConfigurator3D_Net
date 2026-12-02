// Purpose: signals an attempt to add an object whose id is already taken.
// Message: "{typeName} with id {id} already exists."
// Usage:
//   Logic: Scene.AddObject (commit 8) throws it for a duplicate MovableObject id.
//   Api: GlobalExceptionHandler (commit 14) turns it into 409 Conflict.
//   Tests: ExceptionMessageTests, Scene tests (AddObject_DuplicateId_ThrowsDuplicateEntityException),
//          GlobalExceptionHandlerTests.

namespace FurnitureConfigurator3D.Domain.Exceptions;

/// <summary>Thrown when an entity with the same id already exists.</summary>
public sealed class DuplicateEntityException(string typeName, object id)
    : LayoutException($"{typeName} with id {id} already exists.");
