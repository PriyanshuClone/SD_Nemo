using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class minimumwages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchCurrency",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "MinimumWages",
                schema: "dbo",
                columns: table => new
                {
                    MinimumWagesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinWages = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinimumWages", x => x.MinimumWagesId);
                    table.ForeignKey(
                        name: "FK_MinimumWages_Locations_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MinimumWagesCategories",
                schema: "dbo",
                columns: table => new
                {
                    MinimumWagesCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumWagesCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinimumWagesCategories", x => x.MinimumWagesCategoryId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_LocationId",
                schema: "dbo",
                table: "MinimumWages",
                column: "LocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MinimumWages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MinimumWagesCategories",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "BranchCurrency",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies");
        }
    }
}
