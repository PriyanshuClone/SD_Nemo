using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class FieldPayheadCalculationType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CalculationType",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalculationType",
                schema: "dbo",
                table: "PayHeadCalculations");
        }
    }
}
