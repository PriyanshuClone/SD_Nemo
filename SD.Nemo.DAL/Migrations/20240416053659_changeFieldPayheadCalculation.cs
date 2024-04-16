using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changeFieldPayheadCalculation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadCalculations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
