using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddNewField_MappingTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.DropColumn(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateMappings");
        }
    }
}
