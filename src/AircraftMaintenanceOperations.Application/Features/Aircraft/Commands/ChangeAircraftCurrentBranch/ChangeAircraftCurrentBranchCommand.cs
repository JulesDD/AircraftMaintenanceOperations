namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftBranch;

public record ChangeAircraftCurrentBranchCommand(
    Guid AircraftId, 
    Guid CurrentBranchId,
    string Notes) : ICommand<ChangeAircraftBranchResult>;

public record ChangeAircraftBranchResult(bool IsSuccess, string Notes);
