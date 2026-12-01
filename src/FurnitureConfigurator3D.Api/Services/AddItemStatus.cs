namespace FurnitureConfigurator3D.Api.Services;

// Status of the result with which the service LayoutService (method AddItemAsync) reports to the endpoint
// POST /api/layouts/{id}/items in LayoutEndpoints: what happened when an item was added to a layout.
// The endpoint turns each value into an HTTP answer. Not a DTO: it never leaves the server.
public enum AddItemStatus
{
    // The item was added (201).
    Ok,

    // There is no layout with this id (404).
    LayoutNotFound,

    // There is no catalog item with this id (400 with the key CatalogItemId).
    CatalogItemNotFound,

    // The point is outside the room (400 with the key Target).
    OutsideRoom,

    // The layout already holds the maximum number of items (409).
    LimitReached,
}
