using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddBonusRul_EmployeeEligible : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusRules_BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusRuleId",
                principalSchema: "dbo",
                principalTable: "BonusRules",
                principalColumn: "BonusRuleId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusRules_BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "BonusRuleId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }
    }
}
