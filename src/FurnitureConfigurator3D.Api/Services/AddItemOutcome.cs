using FurnitureConfigurator3D.Api.Dtos;

namespace FurnitureConfigurator3D.Api.Services;

// The result with which the service LayoutService (method AddItemAsync) reports to the endpoint
// POST /api/layouts/{id}/items in LayoutEndpoints: the status and, only when it is Ok, the added item.
// The service returns a status instead of throwing, because every case is an expected answer of the endpoint.
// Not a DTO: it never leaves the server; the endpoint sends the client only the item (PlacedItemDto) or an error.
public sealed record AddItemOutcome(
    // What happened.
    AddItemStatus Status,

    // The added item when Status is Ok; null otherwise.
    PlacedItemDto? Item = null);
