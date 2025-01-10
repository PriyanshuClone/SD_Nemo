using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addCoutrystateAddreshDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CityId",
                schema: "dbo",
                table: "AddressDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                schema: "dbo",
                table: "AddressDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "StateId",
                schema: "dbo",
                table: "AddressDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AddressDetailes_CityId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressDetailes_CountryId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressDetailes_StateId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_AddressDetailes_Locations_CityId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "CityId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_AddressDetailes_Locations_CountryId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "CountryId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AddressDetailes_Locations_StateId",
                schema: "dbo",
                table: "AddressDetailes",
                column: "StateId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddressDetailes_Locations_CityId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_AddressDetailes_Locations_CountryId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_AddressDetailes_Locations_StateId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropIndex(
                name: "IX_AddressDetailes_CityId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropIndex(
                name: "IX_AddressDetailes_CountryId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropIndex(
                name: "IX_AddressDetailes_StateId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "CityId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "StateId",
                schema: "dbo",
                table: "AddressDetailes");
        }
    }
}
