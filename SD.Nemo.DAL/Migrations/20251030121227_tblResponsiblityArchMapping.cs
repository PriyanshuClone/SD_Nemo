using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblResponsiblityArchMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ResponsiblityArchMappings",
                schema: "dbo",
                columns: table => new
                {
                    ResponsiblityArchMappingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponsiblityMasterID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResponsiblityArchMappings", x => x.ResponsiblityArchMappingID);
                    table.ForeignKey(
                        name: "FK_ResponsiblityArchMappings_ResponsiblityMasters_ResponsiblityMasterID",
                        column: x => x.ResponsiblityMasterID,
                        principalSchema: "dbo",
                        principalTable: "ResponsiblityMasters",
                        principalColumn: "ResponsiblityMasterID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResponsiblityArchMappings_ResponsiblityMasterID",
                schema: "dbo",
                table: "ResponsiblityArchMappings",
                column: "ResponsiblityMasterID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResponsiblityArchMappings",
                schema: "dbo");
        }
    }
}
