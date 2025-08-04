using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removefKleavesettingmaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropIndex(
                name: "IX_LeaveApplys_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropIndex(
                name: "IX_LeaveApplys_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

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
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "AttendanceRegularizationRequests",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
