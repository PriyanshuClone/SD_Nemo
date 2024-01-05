using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class esirule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Esirules",
                schema: "dbo",
                columns: table => new
                {
                    EsiRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EsiDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EsiEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EsiSalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IncludeEmployerContributionInCtc = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Esirules", x => x.EsiRulesId);
                    table.ForeignKey(
                        name: "FK_Esirules_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Esirules_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Esirules_CompanyBranchId",
                schema: "dbo",
                table: "Esirules",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Esirules_CompanyId",
                schema: "dbo",
                table: "Esirules",
                column: "CompanyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Esirules",
                schema: "dbo");
        }
    }
}
