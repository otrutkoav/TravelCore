using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddTourServicePricePackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PricePackageId",
                table: "TourServices",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TourServices_PricePackageId",
                table: "TourServices",
                column: "PricePackageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TourServices_PricePackageId",
                table: "TourServices");

            migrationBuilder.DropColumn(
                name: "PricePackageId",
                table: "TourServices");
        }
    }
}
