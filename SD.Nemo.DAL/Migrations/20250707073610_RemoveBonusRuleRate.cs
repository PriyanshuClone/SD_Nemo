using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveBonusRuleRate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusRuleRates",
                schema: "dbo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BonusRuleRates",
                schema: "dbo",
                columns: table => new
                {
                    BonusRuleRateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumWagesCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusRuleRatePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusRuleRates", x => x.BonusRuleRateId);
                    table.ForeignKey(
                        name: "FK_BonusRuleRates_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusRuleRates_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "dbo",
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusRuleRates_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusRuleRates_MinimumWagesCategories_MinimumWagesCategoryId",
                        column: x => x.MinimumWagesCategoryId,
                        principalSchema: "dbo",
                        principalTable: "MinimumWagesCategories",
                        principalColumn: "MinimumWagesCategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusRuleRates_CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusRuleRates_DepartmentId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusRuleRates_DesignationId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusRuleRates_MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "MinimumWagesCategoryId");
        }
    }
}
