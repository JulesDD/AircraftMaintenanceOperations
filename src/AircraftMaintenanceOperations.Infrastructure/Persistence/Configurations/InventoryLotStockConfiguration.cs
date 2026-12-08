namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class InventoryLotStockConfiguration
    : IEntityTypeConfiguration<InventoryLotStock>
{
    public void Configure(EntityTypeBuilder<InventoryLotStock> builder)
    {
        builder.HasKey(ils => ils.Id);

        builder.Property(ils => ils.Quantity).IsRequired();
        builder.Property(ils => ils.Condition).IsRequired();
        builder.Property(ils => ils.RowVersion).IsRowVersion();

        builder.HasOne(ils => ils.Lot).WithMany().HasForeignKey(ils => ils.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ils => ils.Location).WithMany().HasForeignKey(ils => ils.InventoryLocationId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ils => new
        {
            ils.InventoryLotId,
            ils.InventoryLocationId,
            ils.Condition
        }).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("CK_InventoryLotStock_Quantity_NonNegative", "[Quantity] >= 0"));
    }
}

