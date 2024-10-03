using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Changes_CompanyStatutoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isPfExpensesIncludeInCTC",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isPfExpensesOverridableAtEmployeeLevel",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isPfExpensesIncludeInCTC",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");

            migrationBuilder.DropColumn(
                name: "isPfExpensesOverridableAtEmployeeLevel",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");
        }
    }
}
