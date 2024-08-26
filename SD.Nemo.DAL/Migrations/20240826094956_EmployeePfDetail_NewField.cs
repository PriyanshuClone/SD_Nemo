using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeePfDetail_NewField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmployeeContributionCalculate",
                schema: "dbo",
                table: "EmployeePfDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployerContributionCalculate",
                schema: "dbo",
                table: "EmployeePfDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PfCalculationOn",
                schema: "dbo",
                table: "EmployeePfDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PfOverridableEmployee",
                schema: "dbo",
                table: "EmployeePfDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeContributionCalculate",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropColumn(
                name: "EmployerContributionCalculate",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropColumn(
                name: "PfCalculationOn",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropColumn(
                name: "PfOverridableEmployee",
                schema: "dbo",
                table: "EmployeePfDetails");
        }
    }
}
