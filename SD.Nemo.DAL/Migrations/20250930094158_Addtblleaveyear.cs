using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addtblleaveyear : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveYears",
                schema: "dbo",
                columns: table => new
                {
                    LeaveYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaveYearName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeaveyearStartDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeaveyearEndDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveYears", x => x.LeaveYearId);
                    table.ForeignKey(
                        name: "FK_LeaveYears_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveYears_CompanyId",
                schema: "dbo",
                table: "LeaveYears",
                column: "CompanyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveYears",
                schema: "dbo");
        }
    }
}
