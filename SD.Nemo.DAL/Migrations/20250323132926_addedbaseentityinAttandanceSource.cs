using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addedbaseentityinAttandanceSource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "RoleClaims",
                newName: "RoleClaims",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "RegularizationTypeMasters",
                newName: "RegularizationTypeMasters",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "HolidayMasters",
                newName: "HolidayMasters",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "EmployeeRoles",
                newName: "EmployeeRoles",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "EmployeeLogins",
                newName: "EmployeeLogins",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "EmployeeEsiDetails",
                newName: "EmployeeEsiDetails",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "EmployeeClaims",
                newName: "EmployeeClaims",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "CompanySetting",
                newName: "CompanySetting",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AttendanceRegularizationRequests",
                newName: "AttendanceRegularizationRequests",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "dbo");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "AttendenceSources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "AttendenceSources",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "AttendenceSources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "AttendenceSources",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "AttendenceSources");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "AttendenceSources");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "AttendenceSources");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "AttendenceSources");

            migrationBuilder.RenameTable(
                name: "RoleClaims",
                schema: "dbo",
                newName: "RoleClaims");

            migrationBuilder.RenameTable(
                name: "RegularizationTypeMasters",
                schema: "dbo",
                newName: "RegularizationTypeMasters");

            migrationBuilder.RenameTable(
                name: "HolidayMasters",
                schema: "dbo",
                newName: "HolidayMasters");

            migrationBuilder.RenameTable(
                name: "EmployeeRoles",
                schema: "dbo",
                newName: "EmployeeRoles");

            migrationBuilder.RenameTable(
                name: "EmployeeLogins",
                schema: "dbo",
                newName: "EmployeeLogins");

            migrationBuilder.RenameTable(
                name: "EmployeeEsiDetails",
                schema: "dbo",
                newName: "EmployeeEsiDetails");

            migrationBuilder.RenameTable(
                name: "EmployeeClaims",
                schema: "dbo",
                newName: "EmployeeClaims");

            migrationBuilder.RenameTable(
                name: "CompanySetting",
                schema: "dbo",
                newName: "CompanySetting");

            migrationBuilder.RenameTable(
                name: "AttendanceRegularizationRequests",
                schema: "dbo",
                newName: "AttendanceRegularizationRequests");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "dbo",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "dbo",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "dbo",
                newName: "AspNetRoles");
        }
    }
}
