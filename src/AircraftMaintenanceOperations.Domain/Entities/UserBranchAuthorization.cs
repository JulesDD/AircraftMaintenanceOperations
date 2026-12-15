namespace AircraftMaintenanceOperations.Domain.Entities;

public class UserBranchAuthorization : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public AuthorizationStatus Status { get; set; } = AuthorizationStatus.Active;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
    public DateTime? EffectiveUntil { get; set; }
    public Guid AuthorizedByUserId { get; set; }
    public User AuthorizedBy { get; set; } = null!;
    public DateTime? RevokedAt { get; set; }
    public Guid? RevokedByUserId { get; set; }
    public User? RevokedBy { get; set; }
    public string AuthorizationReason { get; set; } = string.Empty;
    public string? RevocationReason { get; set; }
}