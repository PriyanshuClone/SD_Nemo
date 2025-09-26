using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addcolumninpolicytbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HalfDays",
                schema: "dbo",
                table: "EmployeeAttendencepolicies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Leaves",
                schema: "dbo",
                table: "EmployeeAttendencepolicies",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HalfDays",
                schema: "dbo",
                table: "EmployeeAttendencepolicies");

            migrationBuilder.DropColumn(
                name: "Leaves",
                schema: "dbo",
                table: "EmployeeAttendencepolicies");
        }
    }
}
