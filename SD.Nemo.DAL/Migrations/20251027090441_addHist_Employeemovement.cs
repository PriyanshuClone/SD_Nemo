using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addHist_Employeemovement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hist_Employeemovements",
                schema: "dbo",
                columns: table => new
                {
                    MovementID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceSouceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MovementTime = table.Column<long>(type: "bigint", nullable: false),
                    LateIn = table.Column<int>(type: "int", nullable: true),
                    EarlyOut = table.Column<int>(type: "int", nullable: true),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_Employeemovements", x => x.MovementID);
                    table.ForeignKey(
                        name: "FK_Hist_Employeemovements_EmployeeAttendanceSources_EmployeeAttendanceSouceId",
                        column: x => x.EmployeeAttendanceSouceId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAttendanceSources",
                        principalColumn: "EmployeeAttendanceSouceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Employeemovements_EmployeeAttendanceSouceId",
                schema: "dbo",
                table: "Hist_Employeemovements",
                column: "EmployeeAttendanceSouceId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_Employeemovements",
                schema: "dbo");
        }
    }
}
