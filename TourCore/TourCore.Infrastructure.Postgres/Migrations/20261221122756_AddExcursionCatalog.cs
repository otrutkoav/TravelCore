using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddExcursionCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 1, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 4 AND "IsSystem" AND "StorageKind" = 0 AND "RoutePointMode" = 0;
                    IF NOT FOUND THEN
                        RAISE EXCEPTION 'Expected non-routing system excursion class 4 with pending storage';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "Excursions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Revision = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CityId = table.Column<int>(type: "integer", nullable: false),
                    MeetingPoint = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EndPoint = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    TimeFrom = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    TimeTo = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    EndDayOffset = table.Column<int>(type: "integer", nullable: true),
                    AllowsWithoutTransport = table.Column<bool>(type: "boolean", nullable: false),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Excursions", x => x.Id);
                    table.CheckConstraint("CK_Excursions_Interval", "(\"TimeFrom\" IS NULL AND \"TimeTo\" IS NULL AND \"EndDayOffset\" IS NULL)\nOR (\"TimeFrom\" IS NOT NULL AND \"TimeTo\" IS NOT NULL AND \"EndDayOffset\" IS NOT NULL\n    AND (\"EndDayOffset\" > 0 OR (\"EndDayOffset\" = 0 AND \"TimeTo\" >= \"TimeFrom\")))");
                    table.ForeignKey(
                        name: "FK_Excursions_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExcursionStartHotels",
                columns: table => new
                {
                    ExcursionId = table.Column<int>(type: "integer", nullable: false),
                    HotelId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcursionStartHotels", x => new { x.ExcursionId, x.HotelId });
                    table.ForeignKey(
                        name: "FK_ExcursionStartHotels_Excursions_ExcursionId",
                        column: x => x.ExcursionId,
                        principalTable: "Excursions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExcursionStartHotels_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExcursionTransports",
                columns: table => new
                {
                    ExcursionId = table.Column<int>(type: "integer", nullable: false),
                    TransportId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcursionTransports", x => new { x.ExcursionId, x.TransportId });
                    table.ForeignKey(
                        name: "FK_ExcursionTransports_Excursions_ExcursionId",
                        column: x => x.ExcursionId,
                        principalTable: "Excursions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExcursionTransports_Transports_TransportId",
                        column: x => x.TransportId,
                        principalTable: "Transports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Excursions_CityId",
                table: "Excursions",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Excursions_Code",
                table: "Excursions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExcursionStartHotels_HotelId",
                table: "ExcursionStartHotels",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_ExcursionTransports_TransportId",
                table: "ExcursionTransports",
                column: "TransportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "ServiceTypes"
                SET "StorageKind" = 0, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                WHERE "Id" = 4 AND "IsSystem" AND "StorageKind" = 1;
                """);

            migrationBuilder.DropTable(
                name: "ExcursionStartHotels");

            migrationBuilder.DropTable(
                name: "ExcursionTransports");

            migrationBuilder.DropTable(
                name: "Excursions");
        }
    }
}
