using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class locationchangethiird : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationTypeId",
                schema: "dbo",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationTypeId",
                schema: "dbo",
                table: "Locations",
                column: "LocationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                schema: "dbo",
                table: "Locations",
                column: "LocationTypeId",
                principalSchema: "dbo",
                principalTable: "LocationTypes",
                principalColumn: "LocationTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_LocationTypes_LocationTypeId",
                schema: "dbo",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_LocationTypeId",
                schema: "dbo",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "LocationTypeId",
                schema: "dbo",
                table: "Locations");
        }
    }
}
