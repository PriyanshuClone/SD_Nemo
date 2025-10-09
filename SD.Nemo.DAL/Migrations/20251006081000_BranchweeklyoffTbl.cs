using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class BranchweeklyoffTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BranchWeeklyoffs",
                schema: "dbo",
                columns: table => new
                {
                    BranchWeeklyoffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WeeklyOffDay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isWeeklyOffDayOverridableAtShiftLevel = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchWeeklyoffs", x => x.BranchWeeklyoffId);
                    table.ForeignKey(
                        name: "FK_BranchWeeklyoffs_CompanyBranches_BranchID",
                        column: x => x.BranchID,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

           

            migrationBuilder.CreateIndex(
                name: "IX_BranchWeeklyoffs_BranchID",
                schema: "dbo",
                table: "BranchWeeklyoffs",
                column: "BranchID");

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchWeeklyoffs",
                schema: "dbo");

           
        }
    }
}
