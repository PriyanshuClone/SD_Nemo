using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changesintblleaverequeststatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "leaveRequestStatus",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                newName: "ApproverStatus");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateofApprover",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "RegularizationRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequestStatuses_AttendanceRegularizationRequests_RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "RegularizationRequestId",
                principalTable: "AttendanceRegularizationRequests",
                principalColumn: "RegularizationRequestId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequestStatuses_AttendanceRegularizationRequests_RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses");

            migrationBuilder.DropIndex(
                name: "IX_LeaveRequestStatuses_RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses");

            migrationBuilder.DropColumn(
                name: "DateofApprover",
                schema: "dbo",
                table: "LeaveRequestStatuses");

            migrationBuilder.DropColumn(
                name: "RegularizationRequestId",
                schema: "dbo",
                table: "LeaveRequestStatuses");

            migrationBuilder.RenameColumn(
                name: "ApproverStatus",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                newName: "leaveRequestStatus");
        }
    }
}
