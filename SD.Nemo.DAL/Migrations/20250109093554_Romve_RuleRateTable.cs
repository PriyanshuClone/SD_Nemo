using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Romve_RuleRateTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusRuleRateId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusRuleRateId",
                principalSchema: "dbo",
                principalTable: "BonusRuleRates",
                principalColumn: "BonusRuleRateId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
