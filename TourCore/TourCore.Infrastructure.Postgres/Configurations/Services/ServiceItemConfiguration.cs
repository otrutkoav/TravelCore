using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class ServiceItemConfiguration : IEntityTypeConfiguration<ServiceItem>
{
    public void Configure(EntityTypeBuilder<ServiceItem> builder)
    {
        builder.ToTable("ServiceItems", table =>
        {
            table.HasCheckConstraint("CK_ServiceItems_Location", """
                "CityId" IS NULL OR "CountryId" IS NULL
                """);
            table.HasCheckConstraint("CK_ServiceItems_Interval", """
                ("TimeFrom" IS NULL AND "TimeTo" IS NULL AND "EndDayOffset" IS NULL)
                OR ("TimeFrom" IS NOT NULL AND "TimeTo" IS NOT NULL AND "EndDayOffset" IS NOT NULL
                    AND ("EndDayOffset" > 0 OR ("EndDayOffset" = 0 AND "TimeTo" >= "TimeFrom")))
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(ServiceItem.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(ServiceItem.NameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(ServiceItem.CodeLength).IsRequired(false);
        builder.HasIndex(x => new { x.ServiceTypeId, x.Code }).IsUnique();
        builder.HasOne<ServiceType>().WithMany().HasForeignKey(x => x.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Variants).WithOne().HasForeignKey(x => x.ServiceItemId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ServiceVariantConfiguration : IEntityTypeConfiguration<ServiceVariant>
{
    public void Configure(EntityTypeBuilder<ServiceVariant> builder)
    {
        builder.ToTable("ServiceVariants");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.ServiceItemId);
        builder.HasMany(x => x.Values).WithOne().HasForeignKey(x => x.VariantId).OnDelete(DeleteBehavior.Restrict);
    }
}
