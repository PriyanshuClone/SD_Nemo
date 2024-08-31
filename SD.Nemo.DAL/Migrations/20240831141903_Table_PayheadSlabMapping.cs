using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_PayheadSlabMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadSlabMappings",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadSlabMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadSlabId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadSlabMappings", x => x.PayHeadSlabMappingId);
                    table.ForeignKey(
                        name: "FK_PayHeadSlabMappings_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId");
                    table.ForeignKey(
                        name: "FK_PayHeadSlabMappings_PayHeadSlabs_PayHeadSlabId",
                        column: x => x.PayHeadSlabId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadSlabs",
                        principalColumn: "PayHeadSlabId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadSlabMappings_PayHeadId",
                schema: "dbo",
                table: "PayHeadSlabMappings",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadSlabMappings_PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadSlabMappings",
                column: "PayHeadSlabId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadSlabMappings",
                schema: "dbo");
        }
    }
}
