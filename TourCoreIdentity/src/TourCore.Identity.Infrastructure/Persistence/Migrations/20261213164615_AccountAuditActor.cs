using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourCore.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AccountAuditActor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActorId",
                table: "IdentitySecurityEvents",
                type: "character varying(450)",
                maxLength: 450,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActorId",
                table: "IdentitySecurityEvents");
        }
    }
}
