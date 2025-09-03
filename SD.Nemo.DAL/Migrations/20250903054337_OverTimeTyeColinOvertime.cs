using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class OverTimeTyeColinOvertime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ProvidedTotalOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProvidedTotalWeekofOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalWeekofOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "OverTimeType",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProvidedTotalOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "ProvidedTotalWeekofOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "TotalWeekofOTHoursInMonth",
                schema: "dbo",
                table: "OverTimeMonthlyDetails");

            migrationBuilder.DropColumn(
                name: "OverTimeType",
                schema: "dbo",
                table: "OvertimeDailyDetails");
        }
    }
}
