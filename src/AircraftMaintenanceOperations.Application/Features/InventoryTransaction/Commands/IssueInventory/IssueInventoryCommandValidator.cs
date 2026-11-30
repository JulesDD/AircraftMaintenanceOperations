namespace AircraftMaintenanceOperations.Application.Features.InventoryTransaction.Commands.IssueInventory;

public class IssueInventoryCommandValidator : AbstractValidator<IssueInventoryCommand>
{
    public IssueInventoryCommandValidator()
    {
        RuleFor(x => x.InventoryPartId).NotEmpty().WithMessage("Please provide Inventory part Id");
        RuleFor(x => x.WorkOrderId).NotEmpty().WithMessage("Please provide Work Order Id");
        RuleFor(x => x.IssueQuantity).GreaterThan(0).WithMessage("Quantity must be greater than zero");
        RuleFor(x => x.Notes).MaximumLength(500).When(x => x.Notes is not null).WithMessage("Reason cannot be greater than 500 characters.");
        RuleFor(x => x.Condition).IsInEnum().WithMessage("Invalid inventory condidtion.");
        RuleFor(x => x.InventoryLocationId).NotEmpty().WithMessage("InventoryLocationId is required.");
    }
}
