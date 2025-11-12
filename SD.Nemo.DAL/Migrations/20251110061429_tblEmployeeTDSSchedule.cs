using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblEmployeeTDSSchedule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeTDSSchedules",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeTDSScheduleID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeTDSHeaderID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonthAndYear = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TDSStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Revised = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeTDSSchedules", x => x.EmployeeTDSScheduleID);
                    table.ForeignKey(
                        name: "FK_EmployeeTDSSchedules_EmployeeTDSHeaders_EmployeeTDSHeaderID",
                        column: x => x.EmployeeTDSHeaderID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeTDSHeaders",
                        principalColumn: "EmployeeTDSHeaderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeTDSSchedules_EmployeeTDSHeaderID",
                schema: "dbo",
                table: "EmployeeTDSSchedules",
                column: "EmployeeTDSHeaderID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeTDSSchedules",
                schema: "dbo");
        }
    }
}
