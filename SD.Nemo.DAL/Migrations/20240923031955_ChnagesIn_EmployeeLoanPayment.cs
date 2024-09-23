using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChnagesIn_EmployeeLoanPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeductFromSalary",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestAmount",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeductFromSalary",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "InterestAmount",
                schema: "dbo",
                table: "EmployeeLoanPayments");
        }
    }
}
