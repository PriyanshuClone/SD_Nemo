using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addhistemployeeattendencetbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hist_EmployeeAttendances",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaveYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AttendanceMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttendanceYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkingDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PresentDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AbsentDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Holidays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeekOffDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CompOffDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LeavesAvailed = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ArrearDays = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalDaysPayable = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NormalDayOvertime = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeekOfDayOvetime = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_EmployeeAttendances", x => x.EmployeeAttendanceId);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeAttendances_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeAttendances_LeaveYears_LeaveYearId",
                        column: x => x.LeaveYearId,
                        principalSchema: "dbo",
                        principalTable: "LeaveYears",
                        principalColumn: "LeaveYearId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeAttendances_EmployeeId",
                schema: "dbo",
                table: "Hist_EmployeeAttendances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeAttendances_LeaveYearId",
                schema: "dbo",
                table: "Hist_EmployeeAttendances",
                column: "LeaveYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_EmployeeAttendances",
                schema: "dbo");
        }
    }
}
