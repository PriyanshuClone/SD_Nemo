using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class professionaltax : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProfessionalTaxes",
                schema: "dbo",
                columns: table => new
                {
                    ProfessionalTaxId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalTaxes", x => x.ProfessionalTaxId);
                    table.ForeignKey(
                        name: "FK_ProfessionalTaxes_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalTaxes_CompanyBranchId",
                schema: "dbo",
                table: "ProfessionalTaxes",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfessionalTaxes",
                schema: "dbo");
        }
    }
}
