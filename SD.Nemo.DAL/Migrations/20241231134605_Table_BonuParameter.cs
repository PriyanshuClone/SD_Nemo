using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_BonuParameter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BonusParameters",
                schema: "dbo",
                columns: table => new
                {
                    BonusParameterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumBonusPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaximumBonusPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EligbiltyMaxSalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusCalculationCelling = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinimumWorkingDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusParameters", x => x.BonusParameterId);
                    table.ForeignKey(
                        name: "FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusParameters_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusParameters",
                schema: "dbo");
        }
    }
}
