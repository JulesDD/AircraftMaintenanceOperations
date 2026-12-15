namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftBranch;

public class ChangeAircraftCurrentBranchCommandValidator : AbstractValidator<ChangeAircraftCurrentBranchCommand>
{
    public ChangeAircraftCurrentBranchCommandValidator()
    {
        RuleFor(x => x.AircraftId).NotEmpty().WithMessage("AircraftId is required.");
        RuleFor(x => x.CurrentBranchId).NotEmpty().WithMessage("BranchId is required.");
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
    }
}
