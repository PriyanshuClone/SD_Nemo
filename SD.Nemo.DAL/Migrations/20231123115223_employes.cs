using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DtMemberDob",
                schema: "dbo",
                table: "EmployeeFamilys");

            migrationBuilder.DropColumn(
                name: "Nominee",
                schema: "dbo",
                table: "EmployeeFamilys");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DtMemberDob",
                schema: "dbo",
                table: "EmployeeFamilys",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Nominee",
                schema: "dbo",
                table: "EmployeeFamilys",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
