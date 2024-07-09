using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class salarychanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId",
                unique: true);
        }
    }
}
