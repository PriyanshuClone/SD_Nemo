using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addFK_LeaveApply : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveApplys");
        }
    }
}
