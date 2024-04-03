using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheadgroupmapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadGroupMappings",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadGroupMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadGroupMappings", x => x.PayHeadGroupMappingId);
                    table.ForeignKey(
                        name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadGroupMappings_PayHeadGroups_PayHeadGroupId",
                        column: x => x.PayHeadGroupId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadGroups",
                        principalColumn: "PayHeadGroupId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "PayHeadGroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadGroupMappings",
                schema: "dbo");
        }
    }
}
