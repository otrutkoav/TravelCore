using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class HotelExtraConfiguration : IEntityTypeConfiguration<HotelExtraType>, IEntityTypeConfiguration<HotelExtraOffer>
{
    public void Configure(EntityTypeBuilder<HotelExtraType> builder)
    {
        builder.ToTable("HotelExtraTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(HotelExtraType.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(HotelExtraType.NameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(HotelExtraType.CodeLength).IsRequired(false);
        builder.HasIndex(x => x.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<HotelExtraOffer> builder)
    {
        builder.ToTable("HotelExtraOffers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Description).HasMaxLength(HotelExtraOffer.DescriptionLength).IsRequired(false);
        builder.HasOne(x => x.Hotel).WithMany().HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ExtraType).WithMany().HasForeignKey(x => x.ExtraTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.HotelId, x.ExtraTypeId }).IsUnique();
    }
}
