using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TourCore.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceParametersAndVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ServiceVariants_ServiceItemId",
                table: "ServiceVariants");

            migrationBuilder.CreateTable(
                name: "ServiceParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ServiceTypeId = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceParameters_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceParameterValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParameterId = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsDisabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceParameterValues", x => x.Id);
                    table.UniqueConstraint("AK_ServiceParameterValues_ParameterId_Id", x => new { x.ParameterId, x.Id });
                    table.ForeignKey(
                        name: "FK_ServiceParameterValues_ServiceParameters_ParameterId",
                        column: x => x.ParameterId,
                        principalTable: "ServiceParameters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceVariantValues",
                columns: table => new
                {
                    VariantId = table.Column<int>(type: "integer", nullable: false),
                    ParameterId = table.Column<int>(type: "integer", nullable: false),
                    ValueId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceVariantValues", x => new { x.VariantId, x.ParameterId });
                    table.ForeignKey(
                        name: "FK_ServiceVariantValues_ServiceParameterValues_ParameterId_Val~",
                        columns: x => new { x.ParameterId, x.ValueId },
                        principalTable: "ServiceParameterValues",
                        principalColumns: new[] { "ParameterId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceVariantValues_ServiceVariants_VariantId",
                        column: x => x.VariantId,
                        principalTable: "ServiceVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVariants_ServiceItemId",
                table: "ServiceVariants",
                column: "ServiceItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceParameters_ServiceTypeId_Code",
                table: "ServiceParameters",
                columns: new[] { "ServiceTypeId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceParameterValues_ParameterId_Code",
                table: "ServiceParameterValues",
                columns: new[] { "ParameterId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVariantValues_ParameterId_ValueId",
                table: "ServiceVariantValues",
                columns: new[] { "ParameterId", "ValueId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceVariantValues");

            migrationBuilder.DropTable(
                name: "ServiceParameterValues");

            migrationBuilder.DropTable(
                name: "ServiceParameters");

            migrationBuilder.DropIndex(
                name: "IX_ServiceVariants_ServiceItemId",
                table: "ServiceVariants");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVariants_ServiceItemId",
                table: "ServiceVariants",
                column: "ServiceItemId",
                unique: true);
        }
    }
}
