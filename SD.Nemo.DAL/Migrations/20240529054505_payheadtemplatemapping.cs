using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheadtemplatemapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadTemplateMappings",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadTemplateMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplateMappings", x => x.PayHeadTemplateMappingId);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateMappings_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateMappings_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadTemplateMappings",
                schema: "dbo");
        }
    }
}
