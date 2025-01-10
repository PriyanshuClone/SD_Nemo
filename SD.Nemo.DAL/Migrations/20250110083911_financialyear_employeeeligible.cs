using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class financialyear_employeeeligible : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEligibiltyDetails_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEligibiltyDetails_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeEligibiltyDetails_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }
    }
}
