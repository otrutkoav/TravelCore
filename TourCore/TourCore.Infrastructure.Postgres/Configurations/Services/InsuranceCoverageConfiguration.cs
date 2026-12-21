using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class InsuranceCoverageConfiguration : IEntityTypeConfiguration<InsuranceCoverageProfile>
{
    public void Configure(EntityTypeBuilder<InsuranceCoverageProfile> builder)
    {
        builder.ToTable("InsuranceCoverageProfiles", table =>
        {
            table.HasCheckConstraint("CK_InsuranceCoverageProfiles_Amounts", """
                ("InsuredAmount" IS NULL OR "InsuredAmount" > 0)
                AND ("Deductible" IS NULL OR "Deductible" >= 0)
                AND ("InsuredAmount" IS NULL OR "Deductible" IS NULL OR "Deductible" <= "InsuredAmount")
                AND (("RateId" IS NOT NULL) = ("InsuredAmount" IS NOT NULL OR "Deductible" IS NOT NULL))
                """);
            table.HasCheckConstraint("CK_InsuranceCoverageProfiles_Risks", """cardinality("Risks") > 0""");
        });
        builder.HasKey(x => x.VariantId);
        builder.Property(x => x.Program).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Territory).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Risks).IsRequired().HasColumnType("text[]");
        builder.Property(x => x.InsuredAmount).HasPrecision(15, 2);
        builder.Property(x => x.Deductible).HasPrecision(15, 2);
        builder.HasOne<ServiceVariant>().WithOne(x => x.Coverage)
            .HasForeignKey<InsuranceCoverageProfile>(x => x.VariantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Rate>().WithMany().HasForeignKey(x => x.RateId).OnDelete(DeleteBehavior.Restrict);
    }
}
