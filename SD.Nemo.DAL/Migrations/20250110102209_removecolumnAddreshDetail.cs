using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removecolumnAddreshDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "CountryName",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "dbo",
                table: "AddressDetailes");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryName",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
