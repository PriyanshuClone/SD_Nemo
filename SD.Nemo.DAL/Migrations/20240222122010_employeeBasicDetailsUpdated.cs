using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employeeBasicDetailsUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
