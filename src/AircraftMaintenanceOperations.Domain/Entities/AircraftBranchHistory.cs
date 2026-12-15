
namespace AircraftMaintenanceOperations.Domain.Entities;

public class AircraftBranchHistory : BaseEntity
{
    public Guid AircraftId { get; set; }
    public Aircraft Aircraft { get; set; } = null!;

    public Guid? PreviousBranchId { get; set; }
    public Branch? PreviousBranch { get; set; }

    public Guid? NewBranchId { get; set; }
    public Branch? NewBranch { get; set; }

    public AircraftBranchChangeType ChangeType { get; set; }

    public Guid ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;

    public DateTime ChangedAt { get; set; }

    public string Reason { get; set; } = string.Empty;
}
