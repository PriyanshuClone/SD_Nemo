using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changesEmployeeEligibiltyDetailbonus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EndYear",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartYear",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "StartYear",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }
    }
}
