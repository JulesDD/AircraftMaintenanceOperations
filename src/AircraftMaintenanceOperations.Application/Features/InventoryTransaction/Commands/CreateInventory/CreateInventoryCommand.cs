namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Commands.CreateInventory;

public record CreateInventoryCommand
(
    string PartNumber,
    string Description,
    InventoryPartType Type,
    InventoryTrackingMode InventoryTrackingMode,
    int MinimumQuantity
) : ICommand<CreateInventoryCommandResult>;

public record CreateInventoryCommandResult(Guid Id);
