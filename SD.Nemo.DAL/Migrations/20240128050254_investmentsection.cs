using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class investmentsection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItInvestmentSections",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentSectionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TInvestmentSectionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentSections", x => x.ItInvestmentSectionsId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItInvestmentSections",
                schema: "dbo");
        }
    }
}
