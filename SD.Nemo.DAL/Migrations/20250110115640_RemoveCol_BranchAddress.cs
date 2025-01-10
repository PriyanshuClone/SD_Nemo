using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveCol_BranchAddress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropColumn(
                name: "CountryName",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.AlterColumn<string>(
                name: "AddressLine",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AddressLine",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryName",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
