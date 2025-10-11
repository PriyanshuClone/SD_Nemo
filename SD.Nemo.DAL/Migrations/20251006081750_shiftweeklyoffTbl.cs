using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class shiftweeklyoffTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShiftWeeklyoffs",
                schema: "dbo",
                columns: table => new
                {
                    ShiftWeeklyoffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WeeklyOffDay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftWeeklyoffs", x => x.ShiftWeeklyoffId);
                    table.ForeignKey(
                        name: "FK_ShiftWeeklyoffs_Shifts_ShiftID",
                        column: x => x.ShiftID,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShiftWeeklyoffs_ShiftID",
                schema: "dbo",
                table: "ShiftWeeklyoffs",
                column: "ShiftID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShiftWeeklyoffs",
                schema: "dbo");
        }
    }
}
