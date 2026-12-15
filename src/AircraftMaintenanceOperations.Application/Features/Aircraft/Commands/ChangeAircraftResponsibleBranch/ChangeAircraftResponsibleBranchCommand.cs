namespace AircraftMaintenanceOperations.Application.Features.Aircraft.Commands.ChangeAircraftResponsibleBranch;

public record ChangeAircraftResponsibleBranchCommand(
    Guid AircraftId, 
    Guid ResponsibleBranchId,
    string Notes) : ICommand<ChangeAircraftResponsibleBranchResult>;
public record ChangeAircraftResponsibleBranchResult(bool IsSuccess, string Notes);