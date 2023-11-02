using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addCompanytables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Companies",
                schema: "dbo",
                columns: table => new
                {
                    GuidCompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TIndustry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TDateFormat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    TDateFieldSeperator = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.GuidCompanyId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Companies",
                schema: "dbo");
        }
    }
}
