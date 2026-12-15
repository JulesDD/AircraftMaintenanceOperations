
namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Configurations;

public class UserBranchAuthorizationConfiguration
    : IEntityTypeConfiguration<UserBranchAuthorization>
{
    public void Configure(EntityTypeBuilder<UserBranchAuthorization> builder)
    {
        builder.HasKey(uba => uba.Id);

        builder.Property(uba => uba.Status).IsRequired();
        builder.Property(uba => uba.EffectiveFrom).IsRequired();
        builder.Property(uba => uba.AuthorizedByUserId).IsRequired();
        builder.Property(uba => uba.AuthorizationReason).IsRequired().HasMaxLength(200);
        builder.Property(uba => uba.RevocationReason).HasMaxLength(200);

        // Employee receiving the authorization
        builder.HasOne(uba => uba.User).WithMany().HasForeignKey(uba => uba.UserId).OnDelete(DeleteBehavior.Restrict);

        // Employee who authorized access
        builder.HasOne(uba => uba.AuthorizedBy).WithMany().HasForeignKey(uba => uba.AuthorizedByUserId).OnDelete(DeleteBehavior.Restrict);

        // Employee who revoked access
        builder.HasOne(uba => uba.RevokedBy).WithMany().HasForeignKey(uba => uba.RevokedByUserId).OnDelete(DeleteBehavior.Restrict);

        // Branch receiving the authorization
        builder.HasOne(uba => uba.Branch).WithMany().HasForeignKey(uba => uba.BranchId).OnDelete(DeleteBehavior.Restrict);

        // Supports employee/branch authorization lookups
        builder.HasIndex(uba => new { uba.UserId, uba.BranchId });
    }
}

