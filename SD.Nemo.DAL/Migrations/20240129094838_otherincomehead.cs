using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class otherincomehead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItOtherSourcesOfIncomeHeads",
                schema: "dbo",
                columns: table => new
                {
                    ItOtherSourcesOfIncomeHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OtherSourcesOfIncomeHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItOtherSourcesOfIncomeHeads", x => x.ItOtherSourcesOfIncomeHeadId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItOtherSourcesOfIncomeHeads",
                schema: "dbo");
        }
    }
}
