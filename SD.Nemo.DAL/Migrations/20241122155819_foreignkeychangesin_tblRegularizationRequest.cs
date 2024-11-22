using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class foreignkeychangesin_tblRegularizationRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RegularizationTypeId",
                table: "AttendanceRegularizationRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AttendanceRegularizationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRegularizationRequests_RegularizationTypeId",
                table: "AttendanceRegularizationRequests",
                column: "RegularizationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                table: "AttendanceRegularizationRequests",
                column: "RegularizationTypeId",
                principalTable: "RegularizationTypeMasters",
                principalColumn: "RegularizationTypeId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceRegularizationRequests_RegularizationTypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "RegularizationTypeId",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AttendanceRegularizationRequests");
        }
    }
}
