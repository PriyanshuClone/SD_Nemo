using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblattendenceModuleandweeklyoff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttendenceModuleSetups",
                schema: "dbo",
                columns: table => new
                {
                    AttendenceModuleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkWeekStart = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkWeekEnd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlexibleWeeklyOff = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendenceModuleSetups", x => x.AttendenceModuleId);
                });

            migrationBuilder.CreateTable(
                name: "Weeklyoffs",
                schema: "dbo",
                columns: table => new
                {
                    weeklyoffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttendenceModuleId = table.Column<int>(type: "int", nullable: false),
                    WeeklyOffDay = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weeklyoffs", x => x.weeklyoffId);
                    table.ForeignKey(
                        name: "FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId",
                        column: x => x.AttendenceModuleId,
                        principalSchema: "dbo",
                        principalTable: "AttendenceModuleSetups",
                        principalColumn: "AttendenceModuleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Weeklyoffs_AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs",
                column: "AttendenceModuleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Weeklyoffs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AttendenceModuleSetups",
                schema: "dbo");
        }
    }
}
