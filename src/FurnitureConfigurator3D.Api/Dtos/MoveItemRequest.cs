using System.ComponentModel.DataAnnotations;

namespace FurnitureConfigurator3D.Api.Dtos;

// The body of POST /api/layouts/{id}/items/{itemId}/move as received by the API (a data transfer object).
// It takes from the client only the target point on the floor (the layout and the item come from the route)
// and keeps the API format independent of the entity PlacedItem. The ranges are checked by ValidationFilter;
// whether the point is inside the room is checked by LayoutService.
public sealed record MoveItemRequest(
    // Target position on the floor along X, in meters (center of the item's base).
    [property: Range(-1000.0, 1000.0)] float X,

    // Target position on the floor along Z, in meters (center of the item's base).
    [property: Range(-1000.0, 1000.0)] float Z);
