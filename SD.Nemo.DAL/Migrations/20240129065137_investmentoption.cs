using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class investmentoption : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItInvestmentOptions",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentOptionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItInvestmentSectionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TInvestmentName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentOptions", x => x.ItInvestmentOptionsId);
                    table.ForeignKey(
                        name: "FK_ItInvestmentOptions_ItInvestmentSections_ItInvestmentSectionsId",
                        column: x => x.ItInvestmentSectionsId,
                        principalSchema: "dbo",
                        principalTable: "ItInvestmentSections",
                        principalColumn: "ItInvestmentSectionsId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentOptions_ItInvestmentSectionsId",
                schema: "dbo",
                table: "ItInvestmentOptions",
                column: "ItInvestmentSectionsId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItInvestmentOptions",
                schema: "dbo");
        }
    }
}
