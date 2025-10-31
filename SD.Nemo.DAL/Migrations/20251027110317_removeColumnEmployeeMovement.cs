using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeColumnEmployeeMovement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarlyOut",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropColumn(
                name: "LateIn",
                schema: "dbo",
                table: "EmployeeMovements");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EarlyOut",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LateIn",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "int",
                nullable: true);
        }
    }
}
