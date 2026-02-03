using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class FaceRecognition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Esirules",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Pfrules",
                schema: "dbo");

            migrationBuilder.AddColumn<string>(
                name: "DeviceId",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "decimal(10,8)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "decimal(11,8)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MatchConfidence",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "decimal(5,4)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceId",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropColumn(
                name: "MatchConfidence",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.CreateTable(
                name: "Esirules",
                schema: "dbo",
                columns: table => new
                {
                    EsiRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsiDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EsiEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsiEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EsiSalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IncludeEmployerContributionInCtc = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pfrules",
                schema: "dbo",
                columns: table => new
                {
                    PfRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IncludeEdliInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludeEmployerContributionInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludePfAdminChargesInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OverridePfEmployeeLevel = table.Column<bool>(type: "bit", nullable: false),
                    PfDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerPensionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfsalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pfrules", x => x.PfRulesId);
                    table.ForeignKey(
                        name: "FK_Pfrules_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pfrules_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_CompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_CompanyId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyId");
        }
    }
}
