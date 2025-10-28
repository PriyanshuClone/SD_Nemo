using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdateCOlSalaryFreezYear : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalaryMonth",
                schema: "dbo",
                table: "SalaryFreezings");

            migrationBuilder.AddColumn<DateTime>(
                name: "SalaryMonthAndYear",
                schema: "dbo",
                table: "SalaryFreezings",
                type: "datetime2",
                nullable: true);

            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalaryMonthAndYear",
                schema: "dbo",
                table: "SalaryFreezings");

            migrationBuilder.AddColumn<string>(
                name: "SalaryMonth",
                schema: "dbo",
                table: "SalaryFreezings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
