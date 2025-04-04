using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddCol_EmployeeAttendence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "WorkingDays",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "decimal(18,2)",
                nullable: true);

           
            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendances_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "UtilityFinancialYearId");

            

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);

            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

           

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendances_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeAttendances");

           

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
