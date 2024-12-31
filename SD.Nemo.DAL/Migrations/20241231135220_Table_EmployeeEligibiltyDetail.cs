using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_EmployeeEligibiltyDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeEligibiltyDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeEligibiltyDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FixedSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalWorkingDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusRatePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusParameterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusRuleRateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEligibiltyDetails", x => x.EmployeeEligibiltyDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId",
                        column: x => x.BonusParameterId,
                        principalSchema: "dbo",
                        principalTable: "BonusParameters",
                        principalColumn: "BonusParameterId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId",
                        column: x => x.BonusRuleRateId,
                        principalSchema: "dbo",
                        principalTable: "BonusRuleRates",
                        principalColumn: "BonusRuleRateId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeEligibiltyDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusRuleRateId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeEligibiltyDetails",
                schema: "dbo");
        }
    }
}
