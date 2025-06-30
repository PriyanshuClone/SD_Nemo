using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addtbllimitjoindesignation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReimburshmentLimitsDesignation",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimburshmentLimitsDesignation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimitsDesignation_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimitsDesignation_ReimburshmentLimits_ReimburshmentLimitsId",
                        column: x => x.ReimburshmentLimitsId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentLimits",
                        principalColumn: "ReimburshmentLimitsId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimitsDesignation_DesignationId",
                schema: "dbo",
                table: "ReimburshmentLimitsDesignation",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimitsDesignation_ReimburshmentLimitsId",
                schema: "dbo",
                table: "ReimburshmentLimitsDesignation",
                column: "ReimburshmentLimitsId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimburshmentLimitsDesignation",
                schema: "dbo");
        }
    }
}
