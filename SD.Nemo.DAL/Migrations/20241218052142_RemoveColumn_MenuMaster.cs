using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveColumn_MenuMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MenuHeader",
                schema: "dbo",
                table: "MenuMasters");

            migrationBuilder.DropColumn(
                name: "MenuSubheader",
                schema: "dbo",
                table: "MenuMasters");

            migrationBuilder.RenameColumn(
                name: "MenuType",
                schema: "dbo",
                table: "MenuMasters",
                newName: "MenuPath");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MenuPath",
                schema: "dbo",
                table: "MenuMasters",
                newName: "MenuType");

            migrationBuilder.AddColumn<string>(
                name: "MenuHeader",
                schema: "dbo",
                table: "MenuMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MenuSubheader",
                schema: "dbo",
                table: "MenuMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
