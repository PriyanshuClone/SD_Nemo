using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addnewtableleaveapplytable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveApplys",
                schema: "dbo",
                columns: table => new
                {
                    LeaveApplyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Startdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Enddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LeaveSettingMasterId = table.Column<int>(type: "int", nullable: false),
                    LeavetypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveApplys", x => x.LeaveApplyId);

                    table.ForeignKey(
                        name: "FK_LeaveApplys_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade); 

                    table.ForeignKey(
                        name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                        column: x => x.LeaveSettingMasterId,
                        principalSchema: "dbo",
                        principalTable: "LeaveSettingMasters",
                        principalColumn: "LeaveSettingMasterId",
                        onDelete: ReferentialAction.NoAction); 

                    table.ForeignKey(
                        name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                        column: x => x.LeavetypeId,
                        principalSchema: "dbo",
                        principalTable: "LeaveTypeMasters",
                        principalColumn: "LeavetypeId",
                        onDelete: ReferentialAction.NoAction); 
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveApplys_EmployeeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveApplys_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveApplys_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeavetypeId");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveApplys",
                schema: "dbo");
        }
    }
}
