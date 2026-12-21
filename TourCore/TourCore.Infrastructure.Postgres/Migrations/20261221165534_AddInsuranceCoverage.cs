using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddInsuranceCoverage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 2, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 6 AND "IsSystem" AND "StorageKind" = 0 AND "RoutePointMode" = 0;
                    IF NOT FOUND THEN
                        RAISE EXCEPTION 'Expected non-routing system insurance class 6 with pending storage';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "InsuranceCoverageProfiles",
                columns: table => new
                {
                    VariantId = table.Column<int>(type: "integer", nullable: false),
                    Program = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Territory = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Risks = table.Column<string[]>(type: "text[]", nullable: false),
                    InsuredAmount = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: true),
                    Deductible = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: true),
                    RateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsuranceCoverageProfiles", x => x.VariantId);
                    table.CheckConstraint("CK_InsuranceCoverageProfiles_Amounts", "(\"InsuredAmount\" IS NULL OR \"InsuredAmount\" > 0)\nAND (\"Deductible\" IS NULL OR \"Deductible\" >= 0)\nAND (\"InsuredAmount\" IS NULL OR \"Deductible\" IS NULL OR \"Deductible\" <= \"InsuredAmount\")\nAND ((\"RateId\" IS NOT NULL) = (\"InsuredAmount\" IS NOT NULL OR \"Deductible\" IS NOT NULL))");
                    table.CheckConstraint("CK_InsuranceCoverageProfiles_Risks", "cardinality(\"Risks\") > 0");
                    table.ForeignKey(
                        name: "FK_InsuranceCoverageProfiles_Rates_RateId",
                        column: x => x.RateId,
                        principalTable: "Rates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InsuranceCoverageProfiles_ServiceVariants_VariantId",
                        column: x => x.VariantId,
                        principalTable: "ServiceVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCoverageProfiles_RateId",
                table: "InsuranceCoverageProfiles",
                column: "RateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "ServiceItems" WHERE "ServiceTypeId" = 6)
                        OR EXISTS (SELECT 1 FROM "ServiceParameters" WHERE "ServiceTypeId" = 6)
                        OR EXISTS (SELECT 1 FROM "InsuranceCoverageProfiles") THEN
                        RAISE EXCEPTION 'Insurance catalog is not empty';
                    END IF;
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 0, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 6 AND "IsSystem" AND "StorageKind" = 2;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "InsuranceCoverageProfiles");
        }
    }
}
