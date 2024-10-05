using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeLoanRecover_ChnagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InstrumentTransactionNo",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionSource",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InstrumentTransactionNo",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "Remarks",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "TransactionSource",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");
        }
    }
}
