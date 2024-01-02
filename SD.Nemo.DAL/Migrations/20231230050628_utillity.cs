using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class utillity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UtilityFinancialYears",
                schema: "dbo",
                columns: table => new
                {
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FinancialYearStarts = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinancialYearEnds = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilityFinancialYears", x => x.UtilityFinancialYearId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UtilityFinancialYears",
                schema: "dbo");
        }
    }
}
