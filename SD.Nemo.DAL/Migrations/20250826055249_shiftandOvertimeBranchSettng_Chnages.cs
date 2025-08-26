using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class shiftandOvertimeBranchSettng_Chnages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarlyEntryIncl",
                schema: "dbo",
                table: "BranchOvertimeSettings");

            migrationBuilder.DropColumn(
                name: "MaxHours",
                schema: "dbo",
                table: "BranchOvertimeSettings");

            migrationBuilder.DropColumn(
                name: "ThresholdHours",
                schema: "dbo",
                table: "BranchOvertimeSettings");

            migrationBuilder.AddColumn<bool>(
                name: "EarlyEntryIncl",
                schema: "dbo",
                table: "Shifts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ThresholdHours",
                schema: "dbo",
                table: "Shifts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "NormalOTRate",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "HolidayOTRate",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarlyEntryIncl",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "ThresholdHours",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.AlterColumn<string>(
                name: "NormalOTRate",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "HolidayOTRate",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "EarlyEntryIncl",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxHours",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThresholdHours",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
