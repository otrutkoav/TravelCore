using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddVisaCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 2, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 5 AND "IsSystem" AND "StorageKind" = 0 AND "RoutePointMode" = 0;
                    IF NOT FOUND THEN
                        RAISE EXCEPTION 'Expected non-routing system visa class 5 with pending storage';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "VisaDeadlines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ServiceItemId = table.Column<int>(type: "integer", nullable: false),
                    CityId = table.Column<int>(type: "integer", nullable: false),
                    ArrivalDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SubmissionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaDeadlines", x => x.Id);
                    table.CheckConstraint("CK_VisaDeadlines_Dates", "\"SubmissionDate\" <= \"ArrivalDate\"");
                    table.ForeignKey(
                        name: "FK_VisaDeadlines_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisaDeadlines_ServiceItems_ServiceItemId",
                        column: x => x.ServiceItemId,
                        principalTable: "ServiceItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VisaDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VisaDocumentCountries",
                columns: table => new
                {
                    DocumentId = table.Column<int>(type: "integer", nullable: false),
                    CountryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaDocumentCountries", x => new { x.DocumentId, x.CountryId });
                    table.ForeignKey(
                        name: "FK_VisaDocumentCountries_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisaDocumentCountries_VisaDocuments_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "VisaDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VisaDeadlines_CityId",
                table: "VisaDeadlines",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "UX_VisaDeadlines_Entry",
                table: "VisaDeadlines",
                columns: new[] { "ServiceItemId", "CityId", "ArrivalDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VisaDocumentCountries_CountryId",
                table: "VisaDocumentCountries",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "ServiceItems" WHERE "ServiceTypeId" = 5)
                        OR EXISTS (SELECT 1 FROM "ServiceParameters" WHERE "ServiceTypeId" = 5)
                        OR EXISTS (SELECT 1 FROM "VisaDocuments") THEN
                        RAISE EXCEPTION 'Remove or export visa catalog data before downgrade';
                    END IF;
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 0, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 5 AND "IsSystem" AND "StorageKind" = 2;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "VisaDeadlines");

            migrationBuilder.DropTable(
                name: "VisaDocumentCountries");

            migrationBuilder.DropTable(
                name: "VisaDocuments");
        }
    }
}
