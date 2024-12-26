using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveKey_MinimumWages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MinimumWages_Locations_LocationId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropIndex(
                name: "IX_MinimumWages_LocationId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropColumn(
                name: "LocationId",
                schema: "dbo",
                table: "MinimumWages");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                schema: "dbo",
                table: "MinimumWages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_LocationId",
                schema: "dbo",
                table: "MinimumWages",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_MinimumWages_Locations_LocationId",
                schema: "dbo",
                table: "MinimumWages",
                column: "LocationId",
                principalSchema: "dbo",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
