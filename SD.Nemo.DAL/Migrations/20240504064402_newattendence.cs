using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class newattendence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArrearDays",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Statu",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalDaysPayable",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArrearDays",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropColumn(
                name: "Statu",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropColumn(
                name: "TotalDaysPayable",
                schema: "dbo",
                table: "EmployeeAttendances");
        }
    }
}
