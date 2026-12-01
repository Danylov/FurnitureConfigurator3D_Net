using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// Create, read and delete layouts (rooms with placed items).
public interface ILayoutService
{
    // Returns all layouts with their item counts, ordered by id.
    Task<IReadOnlyList<LayoutDto>> ListAsync(CancellationToken cancellationToken = default);

    // Returns one layout (room size) with its placed items: for each item its position in the room (X, Z),
    // its angle in degrees and its product name and kind; null if there is no layout with this id.
    Task<LayoutDetailsDto?> GetAsync(int id, CancellationToken cancellationToken = default);

    // Creates an empty layout and returns it.
    Task<LayoutDto> CreateAsync(CreateLayoutRequest request, CancellationToken cancellationToken = default);

    // Deletes a layout together with its items; false if there is no layout with this id.
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
