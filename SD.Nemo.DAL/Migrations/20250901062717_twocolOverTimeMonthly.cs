using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class twocolOverTimeMonthly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalOTHoursINnonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.AddColumn<string>(
                name: "AttendanceMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttendanceYear",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_OverTimeMonthlyDetails_EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                column: "EmployeeID");

            migrationBuilder.AddForeignKey(
                name: "FK_OverTimeMonthlyDetails_EmployeeBasicDetailes_EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                column: "EmployeeID",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OverTimeMonthlyDetails_EmployeeBasicDetailes_EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropIndex(
                name: "IX_OverTimeMonthlyDetails_EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "AttendanceMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "AttendanceYear",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.AddColumn<string>(
                name: "TotalOTHoursINnonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
