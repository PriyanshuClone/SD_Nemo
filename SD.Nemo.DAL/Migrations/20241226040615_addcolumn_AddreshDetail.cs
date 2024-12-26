using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addcolumn_AddreshDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressLine1",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "AddressLine3",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.RenameColumn(
                name: "guidLocationId",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "EmployeeId");

            migrationBuilder.RenameColumn(
                name: "AddressName",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "CountryName");

            migrationBuilder.AlterColumn<string>(
                name: "PinCode",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "dbo",
                table: "AddressDetailes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AddressDetailes_EmployeeId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AddressDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddressDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropIndex(
                name: "IX_AddressDetailes_EmployeeId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "AddressLine",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "guidLocationId");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "AddressName");

            migrationBuilder.AlterColumn<string>(
                name: "PinCode",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddressLine1",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine3",
                schema: "dbo",
                table: "AddressDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
