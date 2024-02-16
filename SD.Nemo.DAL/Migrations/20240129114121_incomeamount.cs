using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class incomeamount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItOtherSourcesOfIncomeAmounts",
                schema: "dbo",
                columns: table => new
                {
                    ItOtherSourcesOfIncomeAmountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItOtherSourcesOfIncomeHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DOtheSourcesOfIncomeDeclaredAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DOtheSourcesOfIncomeActualAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItOtherSourcesOfIncomeAmounts", x => x.ItOtherSourcesOfIncomeAmountId);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeads_ItOtherSourcesOfIncomeHeadId",
                        column: x => x.ItOtherSourcesOfIncomeHeadId,
                        principalSchema: "dbo",
                        principalTable: "ItOtherSourcesOfIncomeHeads",
                        principalColumn: "ItOtherSourcesOfIncomeHeadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_EmployeeId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeadId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "ItOtherSourcesOfIncomeHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItOtherSourcesOfIncomeAmounts",
                schema: "dbo");
        }
    }
}
