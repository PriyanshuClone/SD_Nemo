using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class add_columninShift : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NoOFEmployeesInShift",
                schema: "dbo",
                table: "Shifts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShiftEndDays",
                schema: "dbo",
                table: "Shifts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShiftStartDays",
                schema: "dbo",
                table: "Shifts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoOFEmployeesInShift",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "ShiftEndDays",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "ShiftStartDays",
                schema: "dbo",
                table: "Shifts");
        }
    }
}
