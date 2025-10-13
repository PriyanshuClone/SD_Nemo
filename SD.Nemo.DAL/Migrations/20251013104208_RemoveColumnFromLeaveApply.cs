using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveColumnFromLeaveApply : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys");

            //migrationBuilder.DropIndex(
            //    name: "IX_LeaveApplys_EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys");

            //migrationBuilder.DropColumn(
            //    name: "EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "Source",
                schema: "dbo",
                table: "LeaveApplys");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<Guid>(
            //    name: "EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys",
            //    type: "uniqueidentifier",
            //    nullable: false,
            //    defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Source",
                schema: "dbo",
                table: "LeaveApplys",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_LeaveApplys_EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys",
            //    column: "EmployeeAttendanceId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId",
            //    schema: "dbo",
            //    table: "LeaveApplys",
            //    column: "EmployeeAttendanceId",
            //    principalSchema: "dbo",
            //    principalTable: "EmployeeAttendances",
            //    principalColumn: "EmployeeAttendanceId",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
