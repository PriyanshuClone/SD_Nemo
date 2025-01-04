using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Fk_BonusRuleRate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SerialNumber",
                schema: "dbo",
                table: "MinimumWagesCategories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates",
                type: "uniqueidentifier",
                nullable: true,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_BonusRuleRates_CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRuleRates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRuleRates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates");

            migrationBuilder.DropIndex(
                name: "IX_BonusRuleRates_CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                schema: "dbo",
                table: "MinimumWagesCategories");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "BonusRuleRates");
        }
    }
}
