namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftResponsibleBranch;

public class ChangeAircraftResponsibleBranchCommandValidator : AbstractValidator<ChangeAircraftResponsibleBranchCommand>
{
    public ChangeAircraftResponsibleBranchCommandValidator()
    {
        RuleFor(x => x.AircraftId).NotEmpty().WithMessage("AircraftId is required.");
        RuleFor(x => x.ResponsibleBranchId).NotEmpty().WithMessage("ResponsibleBranchId is required.");
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
    }
}
