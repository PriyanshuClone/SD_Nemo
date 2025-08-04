using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addFK_AttendanceRegularizationRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");
        }
    }
}
