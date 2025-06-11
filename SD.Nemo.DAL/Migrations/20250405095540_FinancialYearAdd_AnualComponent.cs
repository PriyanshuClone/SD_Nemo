using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class FinancialYearAdd_AnualComponent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnnualComponents_UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents",
                column: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualComponents_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualComponents_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropIndex(
                name: "IX_AnnualComponents_UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "AnnualComponents");
        }
    }
}
