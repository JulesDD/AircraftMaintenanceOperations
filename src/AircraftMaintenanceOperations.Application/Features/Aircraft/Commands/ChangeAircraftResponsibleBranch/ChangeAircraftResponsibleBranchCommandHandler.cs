namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftResponsibleBranch;

public class ChangeAircraftResponsibleBranchCommandHandler(IAircraftMaintenanceDbContext DbContext, ICurrentUserService CurrentUser) 
    : ICommandHandler<ChangeAircraftResponsibleBranchCommand, ChangeAircraftResponsibleBranchResult>
{
    public async Task<ChangeAircraftResponsibleBranchResult> Handle(ChangeAircraftResponsibleBranchCommand request, CancellationToken cancellationToken)
    {
        var isAuthorized = CurrentUser.Roles.Any(role => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "OperationsManager", StringComparison.OrdinalIgnoreCase));
        if (!isAuthorized) throw new UnauthorizedAccessException("You are not authorized to change the aircraft's responsible branch.");

        var domainUserId = await CurrentUser.GetDomainUserIdAsync(cancellationToken);

        var aircraft = await DbContext.Aircrafts.FirstOrDefaultAsync(a => a.Id == request.AircraftId, cancellationToken);
        if (aircraft is null) throw new InvalidOperationException("Aircraft could not be found.");

        var responsibleBranch = await DbContext.Branches.FirstOrDefaultAsync(b => b.Id == request.ResponsibleBranchId, cancellationToken);
        if (responsibleBranch is null) throw new InvalidOperationException("Responsible branch could not be found.");

        var result = aircraft.ChangeResponsibleBranch(responsibleBranch, request.Notes, domainUserId);
        if (!result.IsSuccess) throw new InvalidOperationException(result.ErrorMessage);

        await DbContext.SaveChangesAsync(cancellationToken);
        return new ChangeAircraftResponsibleBranchResult(result.IsSuccess, request.Notes);
    }
}