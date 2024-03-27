using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class locationchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.RenameColumn(
                name: "BranchCurrency",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "CurrencyName");

            migrationBuilder.CreateTable(
                name: "Currencies",
                schema: "dbo",
                columns: table => new
                {
                    CurrencyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrencyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrencySymbol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.CurrencyId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Currencies",
                schema: "dbo");

            migrationBuilder.RenameColumn(
                name: "CurrencyName",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "BranchCurrency");

            migrationBuilder.AddColumn<Guid>(
                name: "LocationTypeId",
                schema: "dbo",
                table: "Locations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}
