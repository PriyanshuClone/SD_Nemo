using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class CompanyAddInFinancial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UtilityFinancialYears_CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_UtilityFinancialYears_Companies_CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UtilityFinancialYears_Companies_CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears");

            migrationBuilder.DropIndex(
                name: "IX_UtilityFinancialYears_CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: "dbo",
                table: "UtilityFinancialYears");
        }
    }
}
