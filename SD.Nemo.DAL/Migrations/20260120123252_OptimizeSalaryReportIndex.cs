using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class OptimizeSalaryReportIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Salaries_BranchId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_BranchId_Month_SalaryYear",
                schema: "dbo",
                table: "Salaries",
                columns: new[] { "BranchId", "Month", "SalaryYear" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Salaries_BranchId_Month_SalaryYear",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_BranchId",
                schema: "dbo",
                table: "Salaries",
                column: "BranchId");
        }
    }
}
