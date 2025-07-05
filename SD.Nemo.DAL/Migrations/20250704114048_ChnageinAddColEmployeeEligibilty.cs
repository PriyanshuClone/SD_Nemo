using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChnageinAddColEmployeeEligibilty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndMonth",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartMonth",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndMonth",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "StartMonth",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }
    }
}
