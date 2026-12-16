namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class AircraftBranchHistoryConfiguration : IEntityTypeConfiguration<AircraftBranchHistory>
{
    public void Configure(EntityTypeBuilder<AircraftBranchHistory> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.ChangeType).IsRequired();
        builder.Property(h => h.ChangedAt).IsRequired();
        builder.Property(h => h.Reason).IsRequired().HasMaxLength(500);

        builder.HasOne(h => h.Aircraft).WithMany(a => a.BranchHistory).HasForeignKey(h => h.AircraftId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.PreviousBranch).WithMany().HasForeignKey(h => h.PreviousBranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.NewBranch).WithMany().HasForeignKey(h => h.NewBranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.ChangedByUser).WithMany().HasForeignKey(h => h.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.AircraftId, h.ChangedAt });

        builder.HasIndex(h => new { h.PreviousBranchId, h.ChangedAt });

        builder.HasIndex(h => new { h.NewBranchId, h.ChangedAt });
    }
}
