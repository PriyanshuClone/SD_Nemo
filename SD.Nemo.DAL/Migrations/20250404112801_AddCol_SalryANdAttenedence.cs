using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddCol_SalryANdAttenedence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkingDays",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "decimal(18,2)",
                nullable: true);

           

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "Salaries",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "Salaries");

          

            migrationBuilder.DropIndex(
                name: "IX_Salaries_UtilityFinancialYearId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendances_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropColumn(
                name: "WorkingDays",
                schema: "dbo",
                table: "EmployeeAttendances");
        }
    }
}
