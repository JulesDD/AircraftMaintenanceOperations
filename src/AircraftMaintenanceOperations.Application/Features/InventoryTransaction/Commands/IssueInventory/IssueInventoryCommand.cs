namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Commands.IssueInventory;

public record IssueInventoryCommand(
    Guid InventoryPartId,
    Guid WorkOrderId,
    int IssueQuantity,
    Guid InventoryLocationId,
    InventoryCondition Condition,
    string? Notes) : ICommand<IssueInventoryCommandResult>;

public record IssueInventoryCommandResult(Guid Id);