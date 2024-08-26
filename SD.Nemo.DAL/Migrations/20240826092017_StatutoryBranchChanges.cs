using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class StatutoryBranchChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PfCalculation",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PfOverridableEmployee",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PfCalculation",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");

            migrationBuilder.DropColumn(
                name: "PfOverridableEmployee",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");
        }
    }
}
