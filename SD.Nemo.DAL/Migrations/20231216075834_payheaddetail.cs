using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheaddetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadTemplateDetails",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadTemplateDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplateDetails", x => x.PayHeadTemplateDetailsId);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadTemplateDetails",
                schema: "dbo");
        }
    }
}
