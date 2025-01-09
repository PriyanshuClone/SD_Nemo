using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addfkminimumWages_BonusRuleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules",
                column: "MinimumWagesCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules",
                column: "MinimumWagesCategoryId",
                principalSchema: "dbo",
                principalTable: "MinimumWagesCategories",
                principalColumn: "MinimumWagesCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "BonusRules");
        }
    }
}
