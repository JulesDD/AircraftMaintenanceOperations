namespace AircraftMaintenanceOperations.Application.Features.DTOs;

public record InventoryStockDto
(
    Guid InventoryLocationId,
    string Location,
    InventoryCondition Condition,
    int Quantity
);