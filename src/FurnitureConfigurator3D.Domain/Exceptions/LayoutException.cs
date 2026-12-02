// Purpose: common base class for domain errors of the layout logic, so they form one family
// separate from system exceptions. Its constructor is protected: only derived classes create it.
// Usage: base of DuplicateEntityException and EntityNotFoundException. It is never thrown directly
// and is not caught by its own type: GlobalExceptionHandler (commit 14) maps the derived types.

namespace FurnitureConfigurator3D.Domain.Exceptions;

/// <summary>Base class for domain errors of furniture layouts.</summary>
public class LayoutException : Exception
{
    protected LayoutException(string message)
        : base(message)
    {
    }
}
