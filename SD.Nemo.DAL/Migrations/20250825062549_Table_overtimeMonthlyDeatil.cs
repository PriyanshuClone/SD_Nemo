using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_overtimeMonthlyDeatil : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "CalculatedOT",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "OverTimeMonthlyDetails",
                schema: "dbo",
                columns: table => new
                {
                    OverTimeMonthlyDetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalOTHoursINnonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchOTSettingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalOTHoursInMonth = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OverTimeMonthlyDetails", x => x.OverTimeMonthlyDetailID);
                    table.ForeignKey(
                        name: "FK_OverTimeMonthlyDetails_BranchOvertimeSettings_BranchOTSettingID",
                        column: x => x.BranchOTSettingID,
                        principalSchema: "dbo",
                        principalTable: "BranchOvertimeSettings",
                        principalColumn: "BranchOvertimeSettingID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OverTimeMonthlyDetails_BranchOTSettingID",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                column: "BranchOTSettingID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OverTimeMonthlyDetails",
                schema: "dbo");

            migrationBuilder.AlterColumn<string>(
                name: "CalculatedOT",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
