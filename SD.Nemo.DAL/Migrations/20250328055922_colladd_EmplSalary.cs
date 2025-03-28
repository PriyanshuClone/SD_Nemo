using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class colladd_EmplSalary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MonthlySalaryDeduction",
                schema: "dbo",
                table: "Salaries",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlySalaryNetAmount",
                schema: "dbo",
                table: "Salaries",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MonthlySalaryDeduction",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "MonthlySalaryNetAmount",
                schema: "dbo",
                table: "Salaries");
        }
    }
}
