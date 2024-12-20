using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changesintblattendenceregularizationrequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LeaveSettingMasterId",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LeavetypeId",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequestStatus",
                table: "AttendanceRegularizationRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TotalDays",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                table: "AttendanceRegularizationRequests",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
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
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeaveSettingMasterId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_LeavetypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "RequestStatus",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "TotalDays",
                table: "AttendanceRegularizationRequests");
        }
    }
}
