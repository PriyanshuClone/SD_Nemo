using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class investmentamount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItInvestmentAmounts",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentAmountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ItInvestmentOptionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeclaredInvestmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInvestmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DeclaredEligibleForDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualEligibleForDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentAmounts", x => x.ItInvestmentAmountId);
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_ItInvestmentOptions_ItInvestmentOptionsId",
                        column: x => x.ItInvestmentOptionsId,
                        principalSchema: "dbo",
                        principalTable: "ItInvestmentOptions",
                        principalColumn: "ItInvestmentOptionsId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_EmployeeId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_ItInvestmentOptionsId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "ItInvestmentOptionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItInvestmentAmounts",
                schema: "dbo");
        }
    }
}
