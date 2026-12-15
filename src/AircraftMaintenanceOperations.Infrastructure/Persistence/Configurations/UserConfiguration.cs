namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.Status).HasConversion<string>();

        builder.HasDiscriminator<string>("Discriminator").HasValue<User>("User").HasValue<Pilot>("Pilot").HasValue<Technician>("Technician");

        builder.Property(x => x.EmployeeNumber).HasMaxLength(50).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PhoneNumber).HasMaxLength(20);

        builder.HasOne(u => u.HomeBranch).WithMany().HasForeignKey(u => u.HomeBranchId).OnDelete(DeleteBehavior.Restrict);
    }
}
