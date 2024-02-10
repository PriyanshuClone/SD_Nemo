using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class taxslab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProfessionalTaxSlabs",
                schema: "dbo",
                columns: table => new
                {
                    ProfessionalTaxSlabId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxSlabFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessioanlTaxGrossSalarySlab = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxBasisFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProfessionalTaxPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalTaxSlabs", x => x.ProfessionalTaxSlabId);
                    table.ForeignKey(
                        name: "FK_ProfessionalTaxSlabs_ProfessionalTaxes_ProfessionalTaxId",
                        column: x => x.ProfessionalTaxId,
                        principalSchema: "dbo",
                        principalTable: "ProfessionalTaxes",
                        principalColumn: "ProfessionalTaxId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalTaxSlabs_ProfessionalTaxId",
                schema: "dbo",
                table: "ProfessionalTaxSlabs",
                column: "ProfessionalTaxId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfessionalTaxSlabs",
                schema: "dbo");
        }
    }
}
