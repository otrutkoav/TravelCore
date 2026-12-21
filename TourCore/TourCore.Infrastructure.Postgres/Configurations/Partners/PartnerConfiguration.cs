using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class PartnerConfiguration : IEntityTypeConfiguration<Partner>
{
    public void Configure(EntityTypeBuilder<Partner> builder)
    {
        builder.ToTable("Partners");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(PartnerDetails.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(PartnerDetails.NameLength).IsRequired(false);

        // Existing price blocks reference ID 1. Reserve it for explicit reconciliation.
        builder.Property(x => x.Id).UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 2);
        builder.Property(x => x.FullName).HasMaxLength(PartnerDetails.FullNameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(PartnerDetails.CodeLength).IsRequired(false);
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Roles).WithOne().HasForeignKey(x => x.PartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Roles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
