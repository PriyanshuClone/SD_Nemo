using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChnagesIn_Loan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InterestRate",
                schema: "dbo",
                table: "Loans",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterestType",
                schema: "dbo",
                table: "Loans",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InterestRate",
                schema: "dbo",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "InterestType",
                schema: "dbo",
                table: "Loans");
        }
    }
}
