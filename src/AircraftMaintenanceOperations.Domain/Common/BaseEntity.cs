using AircraftMaintenanceOperations.Domain.Entities;

namespace AircraftMaintenanceOperations.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime? CreatedDate { get; protected set; }
    public DateTime? ModifiedDate { get; protected set; }
    public Guid? HomeBranchId { get; protected set; }
    public Branch? HomeBranch { get; protected set; } = null!;

    public void SetCreatedDate(DateTime createdDate)
    {
        CreatedDate = createdDate;
    }

    public void SetModifiedDate(DateTime modifiedDate)
    {
        ModifiedDate = modifiedDate;
    }
}
