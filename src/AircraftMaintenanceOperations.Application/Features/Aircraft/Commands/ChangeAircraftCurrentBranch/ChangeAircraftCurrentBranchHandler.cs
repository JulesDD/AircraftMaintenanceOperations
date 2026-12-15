namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftBranch;

public class ChangeAircraftCurrentBranchHandler(IAircraftMaintenanceDbContext DbContext, ICurrentUserService CurrentUser) 
    : ICommandHandler<ChangeAircraftCurrentBranchCommand, ChangeAircraftBranchResult>
{
    public async Task<ChangeAircraftBranchResult> Handle(ChangeAircraftCurrentBranchCommand request, CancellationToken cancellationToken)
    {
        var isAuthorized = CurrentUser.Roles.Any(role => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "OperationsManager", StringComparison.OrdinalIgnoreCase));
        if (!isAuthorized) throw new UnauthorizedAccessException("You are not authorized to change the aircraft's branch.");

        var domainUserId = await CurrentUser.GetDomainUserIdAsync(cancellationToken);
        throw new NotImplementedException();
    }
}