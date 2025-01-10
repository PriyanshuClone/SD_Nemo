using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addmigration_BranchAddress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AddressLine",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "CityId",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "StateId",
                schema: "dbo",
                table: "BranchAddressDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_BranchAddressDetails_CityId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchAddressDetails_CountryId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchAddressDetails_StateId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_BranchAddressDetails_Locations_CityId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "CityId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_BranchAddressDetails_Locations_CountryId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "CountryId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BranchAddressDetails_Locations_StateId",
                schema: "dbo",
                table: "BranchAddressDetails",
                column: "StateId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BranchAddressDetails_Locations_CityId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BranchAddressDetails_Locations_CountryId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BranchAddressDetails_Locations_StateId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropIndex(
                name: "IX_BranchAddressDetails_CityId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropIndex(
                name: "IX_BranchAddressDetails_CountryId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropIndex(
                name: "IX_BranchAddressDetails_StateId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropColumn(
                name: "CityId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "dbo",
                table: "BranchAddressDetails");

            migrationBuilder.DropColumn(
                name: "StateId",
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
    }
}
