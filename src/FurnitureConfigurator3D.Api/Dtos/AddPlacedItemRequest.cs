using System.ComponentModel.DataAnnotations;

namespace FurnitureConfigurator3D.Api.Dtos;

// The body of POST /api/layouts/{id}/items as received by the API (a data transfer object).
// It takes from the client only the fields it may set (the layout comes from the route, the id is set by the server)
// and keeps the API format independent of the entity PlacedItem. The attributes are checked by ValidationFilter;
// whether the catalog item exists and the point is inside the room is checked by LayoutService.
public sealed record AddPlacedItemRequest(
    // Id of the catalog item (product) to place.
    int CatalogItemId,

    // Position on the floor along X, in meters (center of the item's base).
    [property: Range(-1000.0, 1000.0)] float X,

    // Position on the floor along Z, in meters (center of the item's base).
    [property: Range(-1000.0, 1000.0)] float Z,

    // Rotation around the vertical Y axis, in degrees; 0 if not given. Stored in the database in radians.
    [property: Range(-360.0, 360.0)] float RotationYDegrees = 0);
