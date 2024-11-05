using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeBasicDetail_changes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfExit",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfJoining",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfExit",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropColumn(
                name: "DateOfJoining",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
