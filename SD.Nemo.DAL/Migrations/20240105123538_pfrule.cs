using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class pfrule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<DateTime>(
            //    name: "EsiEffectiveDate",
            //    schema: "dbo",
            //    table: "Esirules",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Pfrules",
                schema: "dbo",
                columns: table => new
                {
                    PfRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PfEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PfDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerPensionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludeEmployerContributionInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludeEdliInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludePfAdminChargesInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    OverridePfEmployeeLevel = table.Column<bool>(type: "bit", nullable: false),
                    PfsalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    GuidCompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pfrules", x => x.PfRulesId);
                    table.ForeignKey(
                        name: "FK_Pfrules_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pfrules_CompanyBranches_GuidCompanyBranchId",
                        column: x => x.GuidCompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_CompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "GuidCompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pfrules",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "EsiEffectiveDate",
                schema: "dbo",
                table: "Esirules");
        }
    }
}
