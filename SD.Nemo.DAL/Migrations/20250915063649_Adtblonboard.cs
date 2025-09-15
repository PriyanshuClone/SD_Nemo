using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Adtblonboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OnBoardstatuses",
                schema: "dbo",
                columns: table => new
                {
                    BoardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnBoardstatuses", x => x.BoardId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OnBoardstatuses",
                schema: "dbo");
        }
    }
}
