using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblESICalculationMonthLimit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TaxDeduction",
                schema: "dbo",
                table: "EmployeeTDSSchedules",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "ESICalculationMonthLimits",
                schema: "dbo",
                columns: table => new
                {
                    ESICalculationMonthLimitID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ESICalculationMonthLimits", x => x.ESICalculationMonthLimitID);
                    table.ForeignKey(
                        name: "FK_ESICalculationMonthLimits_CompanyBranches_BranchID",
                        column: x => x.BranchID,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ESICalculationMonthLimits_BranchID",
                schema: "dbo",
                table: "ESICalculationMonthLimits",
                column: "BranchID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ESICalculationMonthLimits",
                schema: "dbo");

            migrationBuilder.AlterColumn<decimal>(
                name: "TaxDeduction",
                schema: "dbo",
                table: "EmployeeTDSSchedules",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }
    }
}
