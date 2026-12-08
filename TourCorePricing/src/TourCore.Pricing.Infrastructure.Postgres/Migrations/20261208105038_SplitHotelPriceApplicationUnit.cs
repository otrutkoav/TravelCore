using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourCore.Pricing.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SplitHotelPriceApplicationUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApplicationUnit",
                table: "HotelPriceRules",
                newName: "ApplicationPeriod");

            migrationBuilder.RenameColumn(
                name: "ApplicationUnit",
                table: "HotelPriceComponents",
                newName: "ApplicationPeriod");

            migrationBuilder.RenameColumn(
                name: "ApplicationUnit",
                table: "HotelMealPriceRules",
                newName: "ApplicationPeriod");

            migrationBuilder.AddColumn<byte>(
                name: "ApplicationObject",
                table: "HotelPriceRules",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<byte>(
                name: "ApplicationObject",
                table: "HotelPriceComponents",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<byte>(
                name: "ApplicationObject",
                table: "HotelMealPriceRules",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)1);

            MigrateApplicationUnit(migrationBuilder, "HotelPriceRules");
            MigrateApplicationUnit(migrationBuilder, "HotelPriceComponents");
            MigrateApplicationUnit(migrationBuilder, "HotelMealPriceRules");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            RestoreApplicationUnit(migrationBuilder, "HotelPriceRules");
            RestoreApplicationUnit(migrationBuilder, "HotelPriceComponents");
            RestoreApplicationUnit(migrationBuilder, "HotelMealPriceRules");

            migrationBuilder.DropColumn(
                name: "ApplicationObject",
                table: "HotelPriceRules");

            migrationBuilder.DropColumn(
                name: "ApplicationObject",
                table: "HotelPriceComponents");

            migrationBuilder.DropColumn(
                name: "ApplicationObject",
                table: "HotelMealPriceRules");

            migrationBuilder.RenameColumn(
                name: "ApplicationPeriod",
                table: "HotelPriceRules",
                newName: "ApplicationUnit");

            migrationBuilder.RenameColumn(
                name: "ApplicationPeriod",
                table: "HotelPriceComponents",
                newName: "ApplicationUnit");

            migrationBuilder.RenameColumn(
                name: "ApplicationPeriod",
                table: "HotelMealPriceRules",
                newName: "ApplicationUnit");
        }

        private static void MigrateApplicationUnit(MigrationBuilder migrationBuilder, string table)
        {
            migrationBuilder.Sql($$"""
                UPDATE "{{table}}"
                SET "ApplicationObject" = CASE WHEN "ApplicationPeriod" IN (5, 6) THEN 2 ELSE 1 END,
                    "ApplicationPeriod" = CASE WHEN "ApplicationPeriod" IN (1, 3, 5) THEN 1 ELSE 2 END;
                """);
        }

        private static void RestoreApplicationUnit(MigrationBuilder migrationBuilder, string table)
        {
            migrationBuilder.Sql($$"""
                UPDATE "{{table}}"
                SET "ApplicationPeriod" = CASE
                    WHEN "ApplicationObject" = 2 AND "ApplicationPeriod" = 1 THEN 5
                    WHEN "ApplicationObject" = 2 THEN 6
                    WHEN "ApplicationPeriod" = 1 THEN 3
                    ELSE 4
                END;
                """);
        }
    }
}
