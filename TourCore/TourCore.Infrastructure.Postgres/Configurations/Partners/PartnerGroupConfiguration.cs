using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class PartnerGroupConfiguration : IEntityTypeConfiguration<PartnerGroup>
{
    public void Configure(EntityTypeBuilder<PartnerGroup> builder)
    {
        builder.ToTable("PartnerGroups");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(PartnerDetails.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(PartnerDetails.NameLength).IsRequired(false);
    }
}
