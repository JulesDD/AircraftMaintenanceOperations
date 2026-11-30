namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class InventoryIssuesConfiguration : IEntityTypeConfiguration<InventoryIssue>
{
    public void Configure(EntityTypeBuilder<InventoryIssue> builder)
    {
        builder.HasKey(ii => ii.Id);

        builder.Property(ii => ii.InventoryPartId).IsRequired();
        builder.Property(ii => ii.Notes).HasMaxLength(500);
        builder.Property(ii => ii.QuantityIssued).IsRequired();
        builder.Property(ii => ii.Condition).IsRequired();
        builder.Property(ii => ii.DateIssued).IsRequired();

        builder.HasOne(ii => ii.InventoryPart).WithMany().HasForeignKey(ii => ii.InventoryPartId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ii => ii.WorkOrder).WithMany().HasForeignKey(ii => ii.WorkOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ii => ii.InventoryLocation).WithMany().HasForeignKey(ii => ii.InventoryLocationId).OnDelete(DeleteBehavior.Restrict);

        //Additional database constraints.
        builder.ToTable(table => table.HasCheckConstraint("CK_InventoryIssues_QuantityIssued", "[QuantityIssued] > 0"));
    }
}
