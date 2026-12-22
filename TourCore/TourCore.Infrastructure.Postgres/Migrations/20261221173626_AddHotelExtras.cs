using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddHotelExtras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 1, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 8 AND "IsSystem" AND "StorageKind" = 0 AND "RoutePointMode" = 0;
                    IF NOT FOUND THEN
                        RAISE EXCEPTION 'Expected non-routing system hotel extra class 8 with pending storage';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateTable(
                name: "HotelExtraTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelExtraTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelExtraOffers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HotelId = table.Column<int>(type: "integer", nullable: false),
                    ExtraTypeId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelExtraOffers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HotelExtraOffers_HotelExtraTypes_ExtraTypeId",
                        column: x => x.ExtraTypeId,
                        principalTable: "HotelExtraTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HotelExtraOffers_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HotelExtraOffers_ExtraTypeId",
                table: "HotelExtraOffers",
                column: "ExtraTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HotelExtraOffers_HotelId_ExtraTypeId",
                table: "HotelExtraOffers",
                columns: new[] { "HotelId", "ExtraTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HotelExtraTypes_Code",
                table: "HotelExtraTypes",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "HotelExtraTypes") THEN
                        RAISE EXCEPTION 'Hotel extra catalog is not empty';
                    END IF;
                    UPDATE "ServiceTypes"
                    SET "StorageKind" = 0, "Revision" = "Revision" + 1, "UpdatedAt" = NOW()
                    WHERE "Id" = 8 AND "IsSystem" AND "StorageKind" = 1;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "HotelExtraOffers");

            migrationBuilder.DropTable(
                name: "HotelExtraTypes");
        }
    }
}
