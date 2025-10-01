using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddtblEmployeeleaveencashment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeLeaveEncashments",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLeaveEncashmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LeaveYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LeavetypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApplicationDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfDaysToEncash = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Basic = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DA = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLeaveEncashments", x => x.EmployeeLeaveEncashmentId);
                    table.ForeignKey(
                        name: "FK_EmployeeLeaveEncashments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_EmployeeLeaveEncashments_LeaveTypeMasters_LeavetypeId",
                        column: x => x.LeavetypeId,
                        principalSchema: "dbo",
                        principalTable: "LeaveTypeMasters",
                        principalColumn: "LeavetypeId");
                    table.ForeignKey(
                        name: "FK_EmployeeLeaveEncashments_LeaveYears_LeaveYearId",
                        column: x => x.LeaveYearId,
                        principalSchema: "dbo",
                        principalTable: "LeaveYears",
                        principalColumn: "LeaveYearId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeaveEncashments_EmployeeId",
                schema: "dbo",
                table: "EmployeeLeaveEncashments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeaveEncashments_LeavetypeId",
                schema: "dbo",
                table: "EmployeeLeaveEncashments",
                column: "LeavetypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeaveEncashments_LeaveYearId",
                schema: "dbo",
                table: "EmployeeLeaveEncashments",
                column: "LeaveYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeLeaveEncashments",
                schema: "dbo");
        }
    }
}
