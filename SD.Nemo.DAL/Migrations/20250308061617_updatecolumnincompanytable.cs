using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class updatecolumnincompanytable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AdjustForDST",
                schema: "dbo",
                table: "Companies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TimeDisplayFormat",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TimeFormat",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Timezone",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "CompanySetting",
                columns: table => new
                {
                    CompanySettingsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateSeparator = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    TimeFormat = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TimeDisplayFormat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Timezone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AdjustForDST = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanySetting", x => x.CompanySettingsId);
                    table.ForeignKey(
                        name: "FK_CompanySetting_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanySetting_CompanyId",
                table: "CompanySetting",
                column: "CompanyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanySetting");

            migrationBuilder.DropColumn(
                name: "AdjustForDST",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TimeDisplayFormat",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TimeFormat",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Timezone",
                schema: "dbo",
                table: "Companies");
        }
    }
}
