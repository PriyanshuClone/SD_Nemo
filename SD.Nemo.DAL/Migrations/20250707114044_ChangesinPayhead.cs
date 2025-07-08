using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChangesinPayhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisbursementFrequency",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MonthsToSpread",
                schema: "dbo",
                table: "PayHeads",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartMonthOfDisbursement",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisbursementFrequency",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "MonthsToSpread",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "StartMonthOfDisbursement",
                schema: "dbo",
                table: "PayHeads");
        }
    }
}
