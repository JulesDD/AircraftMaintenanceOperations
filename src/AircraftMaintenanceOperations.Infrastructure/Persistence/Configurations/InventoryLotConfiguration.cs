namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class InventoryLotConfiguration : IEntityTypeConfiguration<InventoryLot>
{

    public void Configure(EntityTypeBuilder<InventoryLot> builder)
    {
        builder.HasKey(il => il.Id);
        builder.Property(il => il.InventoryPartId).IsRequired();
        builder.Property(il => il.LotNumber).IsRequired().HasMaxLength(50);
        builder.Property(il => il.Manufacturer).IsRequired().HasMaxLength(50);
        builder.Property(il => il.Supplier).IsRequired().HasMaxLength(50);
        builder.Property(il => il.ExpiryDate).IsRequired(false);
        builder.Property(il => il.DateReceived).IsRequired();
        builder.HasOne(il => il.Part).WithMany().HasForeignKey(il => il.InventoryPartId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(il => new
        {
            il.InventoryPartId,
            il.Manufacturer,
            il.LotNumber
        }).IsUnique();
    }

}
