using System.ComponentModel.DataAnnotations;

namespace FurnitureConfigurator3D.Api.Dtos;

// The body of POST /api/layouts as received by the API (a data transfer object).
// It takes from the client only the fields it may set (the id and the creation time are set by the server)
// and keeps the API format independent of the entity Layout. The attributes are checked by ValidationFilter.
public sealed record CreateLayoutRequest(
    // Layout name; required, 1 to 100 characters.
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,

    // Room size along X, in meters, from 2 to 30; 6 if not given.
    // Double bounds: with int bounds Range would round the float value (1.6 would pass as 2).
    [property: Range(2.0, 30.0)] float RoomWidth = 6,

    // Room size along Z, in meters, from 2 to 30; 5 if not given.
    [property: Range(2.0, 30.0)] float RoomDepth = 5);
