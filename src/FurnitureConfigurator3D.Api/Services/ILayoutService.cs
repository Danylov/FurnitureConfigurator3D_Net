using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// Create, read and delete layouts (rooms with placed items) and the items placed in them.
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

    // Places a catalog item in a layout; the status tells whether it was added and, if not, why.
    Task<AddItemOutcome> AddItemAsync(int layoutId, AddPlacedItemRequest request, CancellationToken cancellationToken = default);

    // Removes an item from a layout; false if the layout has no item with this id.
    Task<bool> RemoveItemAsync(int layoutId, int itemId, CancellationToken cancellationToken = default);

    // Returns a placed item together with the room it stands in; null if there is no item with this id.
    Task<PlacedItemLocationDto?> GetItemAsync(int itemId, CancellationToken cancellationToken = default);
}
