using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Transportation.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class ExcursionConfiguration : IEntityTypeConfiguration<Excursion>
{
    public void Configure(EntityTypeBuilder<Excursion> builder)
    {
        builder.ToTable("Excursions", table => table.HasCheckConstraint("CK_Excursions_Interval", """
            ("TimeFrom" IS NULL AND "TimeTo" IS NULL AND "EndDayOffset" IS NULL)
            OR ("TimeFrom" IS NOT NULL AND "TimeTo" IS NOT NULL AND "EndDayOffset" IS NOT NULL
                AND ("EndDayOffset" > 0 OR ("EndDayOffset" = 0 AND "TimeTo" >= "TimeFrom")))
            """));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(Excursion.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(Excursion.NameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(Excursion.CodeLength).IsRequired(false);
        builder.Property(x => x.MeetingPoint).HasMaxLength(Excursion.PlaceLength).IsRequired(false);
        builder.Property(x => x.EndPoint).HasMaxLength(Excursion.PlaceLength).IsRequired(false);
        builder.Property(x => x.Description).HasMaxLength(Excursion.DescriptionLength).IsRequired(false);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.StartHotels).WithOne().HasForeignKey(x => x.ExcursionId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.StartHotels).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(x => x.Transports).WithOne().HasForeignKey(x => x.ExcursionId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Transports).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ExcursionStartHotelConfiguration : IEntityTypeConfiguration<ExcursionStartHotel>
{
    public void Configure(EntityTypeBuilder<ExcursionStartHotel> builder)
    {
        builder.ToTable("ExcursionStartHotels");
        builder.HasKey(x => new { x.ExcursionId, x.HotelId });
        builder.HasOne<Hotel>().WithMany().HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ExcursionTransportConfiguration : IEntityTypeConfiguration<ExcursionTransport>
{
    public void Configure(EntityTypeBuilder<ExcursionTransport> builder)
    {
        builder.ToTable("ExcursionTransports");
        builder.HasKey(x => new { x.ExcursionId, x.TransportId });
        builder.HasOne<Transport>().WithMany().HasForeignKey(x => x.TransportId).OnDelete(DeleteBehavior.Restrict);
    }
}
