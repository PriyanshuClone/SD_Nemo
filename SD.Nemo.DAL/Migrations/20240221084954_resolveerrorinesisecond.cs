using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class resolveerrorinesisecond : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DtEmployeeEsiEffectiveDate",
                table: "EmployeeEsiDetails",
                newName: "EmployeeEsiEffectiveDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeEsiEffectiveDate",
                table: "EmployeeEsiDetails",
                newName: "DtEmployeeEsiEffectiveDate");
        }
    }
}
