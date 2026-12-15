namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.AddressLine1).IsRequired().HasMaxLength(150);
        builder.Property(b => b.AddressLine2).HasMaxLength(150);
        builder.Property(b => b.City).IsRequired().HasMaxLength(100);
        builder.Property(b => b.ProvinceState).IsRequired().HasMaxLength(100);
        builder.Property(b => b.PostalCode).HasMaxLength(20);
        builder.Property(b => b.Country).IsRequired().HasMaxLength(100);
        builder.Property(b => b.AirportIcaoCode).HasMaxLength(4);
        builder.Property(b => b.PhoneNumber).HasMaxLength(20);
        builder.Property(b => b.Email).HasMaxLength(256);
        builder.Property(b => b.Code).IsRequired().HasMaxLength(20);
        builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
        builder.Property(b => b.Status).IsRequired();

        builder.HasIndex(b => new { b.OrganizationId, b.Code }).IsUnique();

        builder.HasOne(b => b.Organization).WithMany(o => o.Branches).HasForeignKey(b => b.OrganizationId).OnDelete(DeleteBehavior.Restrict);
    }   
}
