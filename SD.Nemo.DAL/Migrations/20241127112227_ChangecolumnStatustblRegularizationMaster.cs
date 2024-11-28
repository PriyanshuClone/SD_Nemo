using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChangecolumnStatustblRegularizationMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RegularizationTypeMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "RegularizationTypeMasters");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
