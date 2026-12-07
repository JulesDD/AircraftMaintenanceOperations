namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class InventorySerialNumberConfiguration : IEntityTypeConfiguration<InventorySerialNumber>
{
    public void Configure(EntityTypeBuilder<InventorySerialNumber> builder)
    {
        builder.HasKey(isn => isn.Id);

        builder.Property(isn => isn.InventoryPartId).IsRequired();
        builder.Property(isn => isn.InventoryLotId).IsRequired(false);
        builder.Property(isn => isn.InventoryLocationId).IsRequired(false);
        builder.Property(isn => isn.SerialNumber).IsRequired().HasMaxLength(100);
        builder.Property(isn => isn.Condition).IsRequired();
        builder.Property(isn => isn.Status).IsRequired();

        builder.HasOne(isn => isn.Part).WithMany().HasForeignKey(isn => isn.InventoryPartId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(isn => isn.Lot).WithMany().HasForeignKey(isn => isn.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(isn => isn.Location).WithMany().HasForeignKey(isn => isn.InventoryLocationId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(isn => new { isn.InventoryPartId, isn.SerialNumber }).IsUnique();
    }
}