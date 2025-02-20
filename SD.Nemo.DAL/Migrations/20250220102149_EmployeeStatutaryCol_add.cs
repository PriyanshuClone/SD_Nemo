using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeStatutaryCol_add : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TDSRegime",
                schema: "dbo",
                table: "EmployeeStatutoryIdentityNos",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TDSRegime",
                schema: "dbo",
                table: "EmployeeStatutoryIdentityNos");
        }
    }
}
