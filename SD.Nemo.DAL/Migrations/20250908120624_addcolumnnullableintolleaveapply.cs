using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addcolumnnullableintolleaveapply : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.AlterColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                schema: "dbo",
                table: "LeaveApplys",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveApplys_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "EmployeeAttendanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "EmployeeAttendanceId",
                principalSchema: "dbo",
                principalTable: "EmployeeAttendances",
                principalColumn: "EmployeeAttendanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropIndex(
                name: "IX_LeaveApplys_EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "EmployeeAttendanceId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "Source",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.AlterColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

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
