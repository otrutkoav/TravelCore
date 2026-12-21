using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class PartnerRoleConfiguration : IEntityTypeConfiguration<PartnerRole>
{
    public void Configure(EntityTypeBuilder<PartnerRole> builder)
    {
        builder.ToTable("PartnerRoles", table => table.HasCheckConstraint(
            "CK_PartnerRoles_RoleCode", "\"RoleCode\" IN ('Supplier', 'Agent')"));
        builder.HasKey(x => new { x.PartnerId, x.RoleCode });
        builder.Property(x => x.RoleCode).HasMaxLength(32);
    }
}
