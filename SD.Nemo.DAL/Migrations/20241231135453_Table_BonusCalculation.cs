using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_BonusCalculation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BonusCalculations",
                schema: "dbo",
                columns: table => new
                {
                    BonusCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FixedSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaidSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinimumWageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaximumWageCelling = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusWage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusCalculationValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Month = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Eligibility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeEligibiltyDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusCalculations", x => x.BonusCalculationId);
                    table.ForeignKey(
                        name: "FK_BonusCalculations_EmployeeEligibiltyDetails_EmployeeEligibiltyDetailId",
                        column: x => x.EmployeeEligibiltyDetailId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeEligibiltyDetails",
                        principalColumn: "EmployeeEligibiltyDetailId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusCalculations_EmployeeEligibiltyDetailId",
                schema: "dbo",
                table: "BonusCalculations",
                column: "EmployeeEligibiltyDetailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusCalculations",
                schema: "dbo");
        }
    }
}
