namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Commands.IssueInventory;

public class IssueInventoryCommandHandler(IAircraftMaintenanceDbContext DbContext, ICurrentUserService CurrentUser) : ICommandHandler<IssueInventoryCommand, IssueInventoryCommandResult>
{
    public async Task<IssueInventoryCommandResult> Handle(IssueInventoryCommand command, CancellationToken cancellationToken)
    {
        var isAuthorized = CurrentUser.Roles.Any(role => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "InventoryClerk", StringComparison.OrdinalIgnoreCase));
        if (!isAuthorized) throw new UnauthorizedAccessException("You are not authorized to issue inventory.");

        var domainUserId = await CurrentUser.GetDomainUserIdAsync(cancellationToken);

        var inventoryStock = await DbContext.InventoryStocks.FirstOrDefaultAsync(s => s.InventoryPartId == command.InventoryPartId &&
                s.InventoryLocationId == command.InventoryLocationId && s.Condition == command.Condition, cancellationToken);
        if (inventoryStock is null) throw new InvalidOperationException("No stock balance was found for the specified part, location, and condition.");

        var inventoryLocation = await DbContext.InventoryLocations.FirstOrDefaultAsync(l => l.Id == command.InventoryLocationId, cancellationToken);
        if (inventoryLocation is null) throw new InvalidOperationException("Inventory location could not be found.");
        if (!inventoryLocation.IsActive) throw new InvalidOperationException("Cannot issue inventory in an inactive location.");

        var workOrder = await DbContext.WorkOrders.FirstOrDefaultAsync(wo => wo.Id == command.WorkOrderId, cancellationToken);
        if (workOrder is null) throw new InvalidOperationException("Work order could not be found.");
        if (workOrder.WorkOrderStatus != WorkOrderStatus.InProgress) throw new InvalidOperationException("Inventory can only be issued to work orders that are in progress.");

        var quantityBefore = inventoryStock.Quantity;

        var result = inventoryStock.DecreaseQuantity(command.IssueQuantity);
        if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage);

        var quantityAfter = inventoryStock.Quantity;

        var issuedAt = DateTime.UtcNow;

        var inventoryIssue = InventoryIssue.Create(
            inventoryStock.InventoryPartId,
            workOrder.Id,
            inventoryLocation.Id,
            inventoryStock.Condition,
            command.IssueQuantity,
            domainUserId,
            issuedAt,
            command.Notes);

        var inventoryTransaction = Domain.Entities.InventoryTransaction.Create(
            inventoryStock.InventoryPartId,
            InventoryTransactionType.Issue,
            inventoryStock.Condition,
            command.IssueQuantity,
            quantityBefore,
            quantityAfter,
            inventoryStock.InventoryLocationId,
            workOrder.Id,
            domainUserId,
            issuedAt,
            reason: command.Notes);

        DbContext.InventoryIssues.Add(inventoryIssue);
        DbContext.InventoryTransactions.Add(inventoryTransaction);

        try
        {
            await DbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Failed to save inventory issue: {ex.InnerException?.Message ?? ex.Message}", ex);
        }

        return new IssueInventoryCommandResult(inventoryTransaction.Id);
    }
}
