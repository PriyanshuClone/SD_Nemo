using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addfk_BonusRuleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchID",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_CompanyBranchID",
                schema: "dbo",
                table: "BonusRules",
                column: "CompanyBranchID");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_CompanyBranches_CompanyBranchID",
                schema: "dbo",
                table: "BonusRules",
                column: "CompanyBranchID",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_CompanyBranches_CompanyBranchID",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_CompanyBranchID",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "CompanyBranchID",
                schema: "dbo",
                table: "BonusRules");
        }
    }
}
