using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class privious : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItPreviousEmployments",
                schema: "dbo",
                columns: table => new
                {
                    ItPreviousEmploymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncomeAfterExemptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncomeTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProfessionalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployeePfamount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LeaveEncashmentAmountExemptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItPreviousEmployments", x => x.ItPreviousEmploymentId);
                    table.ForeignKey(
                        name: "FK_ItPreviousEmployments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItPreviousEmployments_EmployeeId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItPreviousEmployments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItPreviousEmployments",
                schema: "dbo");
        }
    }
}
