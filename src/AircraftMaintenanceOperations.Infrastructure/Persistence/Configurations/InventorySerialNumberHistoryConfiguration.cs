namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class InventorySerialNumberHistoryConfiguration : IEntityTypeConfiguration<InventorySerialNumberHistory>
{
    public void Configure(EntityTypeBuilder<InventorySerialNumberHistory> builder)
    {
        builder.HasKey(isnh => isnh.Id);

        builder.Property(isnh => isnh.InventorySerialNumberId).IsRequired();
        builder.Property(isnh => isnh.PreviousStatus).IsRequired(false);
        builder.Property(isnh => isnh.NewStatus).IsRequired();
        builder.Property(isnh => isnh.PreviousCondition).IsRequired(false);
        builder.Property(isnh => isnh.NewCondition).IsRequired();
        builder.Property(isnh => isnh.PerformedByUserId).IsRequired();
        builder.Property(isnh => isnh.OccurredAtUtc).IsRequired();
        builder.Property(isnh => isnh.Reason).IsRequired(false).HasMaxLength(500);
        builder.Property(isnh => isnh.WorkOrderId).IsRequired(false);

        builder.HasOne(isnh => isnh.SerialNumber).WithMany().HasForeignKey(isnh => isnh.InventorySerialNumberId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(isnh => new { isnh.InventorySerialNumberId, isnh.OccurredAtUtc });
    }
}