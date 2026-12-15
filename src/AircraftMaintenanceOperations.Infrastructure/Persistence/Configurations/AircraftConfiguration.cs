namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasMany(a => a.MaintenanceRequests).WithOne().HasForeignKey(mr => mr.AircraftId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.CurrentPilotId);
        builder.HasIndex(a => a.TailNumber).IsUnique();
        builder.HasIndex(a => a.ResponsibleBranchId);
        builder.HasIndex(a => a.CurrentBranchId);

        builder.Property(a => a.TailNumber).IsRequired().HasMaxLength(6);
        builder.Property(a => a.Manufacturer).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Model).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Year).IsRequired();
        builder.Property(a => a.SerialNumber).IsRequired().HasMaxLength(20);
        builder.Property(a => a.CurrentAirport).IsRequired().HasMaxLength(4);
        builder.Property(a => a.Status).IsRequired().HasConversion<string>();

        // Branch responsible for aircraft maintenance
        builder.HasOne(a => a.ResponsibleBranch).WithMany().HasForeignKey(a => a.ResponsibleBranchId).OnDelete(DeleteBehavior.Restrict);

        // Branch where aircraft is physically located
        builder.HasOne(a => a.CurrentBranch).WithMany().HasForeignKey(a => a.CurrentBranchId).OnDelete(DeleteBehavior.Restrict);
    }
}
