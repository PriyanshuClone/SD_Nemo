using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_ReimburshmentMastr : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReimburshmentMasters",
                schema: "dbo",
                columns: table => new
                {
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimburshmentMasters", x => x.ReimburshmentMasterId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimburshmentMasters",
                schema: "dbo");
        }
    }
}
