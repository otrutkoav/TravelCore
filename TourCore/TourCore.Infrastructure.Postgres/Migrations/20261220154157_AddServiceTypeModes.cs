using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceTypeModes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "ServiceTypes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<short>(
                name: "RoutePointMode",
                table: "ServiceTypes",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "StorageKind",
                table: "ServiceTypes",
                type: "smallint",
                nullable: false,
                defaultValue: (short)2);

            // Only the IDs in SeedStandardServiceTypes are reserved. Keep legacy routing flags.
            migrationBuilder.Sql("""
                UPDATE "ServiceTypes"
                SET "IsSystem" = "Id" IN (1,2,3,4,5,6,7,8,9,10,12,13,14,15),
                    "StorageKind" = CASE
                        WHEN "Id" IN (1,2,3,14,15) THEN 1
                        WHEN "Id" IN (4,5,6,7,8,9,10,12,13) THEN 0
                        ELSE 2 END,
                    "RoutePointMode" = CASE
                        WHEN NOT "IsRoute" THEN 0
                        WHEN "Id" IN (1,3,14,15) THEN 1
                        WHEN "Id" IN (4,5,6,7,8,9,10,12,13) THEN 3
                        ELSE 2 END
                """);

            migrationBuilder.DropColumn(
                name: "IsRoute",
                table: "ServiceTypes");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ServiceTypes_Modes",
                table: "ServiceTypes",
                sql: "(\"StorageKind\" IN (0, 1, 2) AND \"RoutePointMode\" BETWEEN 0 AND 3)\nAND (\"IsSystem\" OR \"StorageKind\" = 2)\nAND (\"StorageKind\" <> 2 OR \"RoutePointMode\" IN (0, 2))\nAND (\"RoutePointMode\" <> 1 OR \"StorageKind\" = 1)\nAND (\"RoutePointMode\" <> 3 OR \"StorageKind\" = 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ServiceTypes_Modes",
                table: "ServiceTypes");

            migrationBuilder.AddColumn<bool>(
                name: "IsRoute",
                table: "ServiceTypes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("""
                UPDATE "ServiceTypes" SET "IsRoute" = "RoutePointMode" <> 0
                """);

            migrationBuilder.DropColumn(
                name: "RoutePointMode",
                table: "ServiceTypes");

            migrationBuilder.DropColumn(
                name: "StorageKind",
                table: "ServiceTypes");

            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "ServiceTypes");
        }
    }
}
