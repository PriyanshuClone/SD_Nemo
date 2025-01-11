using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removekey_bonusparameter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters");

            migrationBuilder.DropIndex(
                name: "IX_BonusParameters_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_BonusParameters_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters",
                column: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusParameters",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
