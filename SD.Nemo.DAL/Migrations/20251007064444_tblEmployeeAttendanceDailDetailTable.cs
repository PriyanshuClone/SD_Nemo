using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblEmployeeAttendanceDailDetailTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employeeAttendanceDailyDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAttendanceDailyDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LateIn = table.Column<int>(type: "int", nullable: true),
                    EarlyOut = table.Column<int>(type: "int", nullable: true),
                    InTime = table.Column<long>(type: "bigint", nullable: false),
                    OutTime = table.Column<long>(type: "bigint", nullable: false),
                    TotalHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DayType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DayStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttendanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employeeAttendanceDailyDetails", x => x.EmployeeAttendanceDailyDetailId);
                    table.ForeignKey(
                        name: "FK_employeeAttendanceDailyDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_employeeAttendanceDailyDetails_Shifts_ShiftID",
                        column: x => x.ShiftID,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_employeeAttendanceDailyDetails_EmployeeId",
                schema: "dbo",
                table: "employeeAttendanceDailyDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_employeeAttendanceDailyDetails_ShiftID",
                schema: "dbo",
                table: "employeeAttendanceDailyDetails",
                column: "ShiftID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employeeAttendanceDailyDetails",
                schema: "dbo");
        }
    }
}
