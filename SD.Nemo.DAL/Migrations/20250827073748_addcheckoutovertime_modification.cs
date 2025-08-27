using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addcheckoutovertime_modification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeDailyDetails_MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropColumn(
                name: "MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "CheckinMovementID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "CheckOutMovementID");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "ApprovedByEmployeeID",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "CheckinMovementID",
                principalSchema: "dbo",
                principalTable: "EmployeeMovements",
                principalColumn: "MovementID");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "CheckOutMovementID",
                principalSchema: "dbo",
                principalTable: "EmployeeMovements",
                principalColumn: "MovementID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeDailyDetails_CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeDailyDetails_CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropColumn(
                name: "CheckOutMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.DropColumn(
                name: "CheckinMovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "MovementID");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "ApprovedByEmployeeID",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeDailyDetails_EmployeeMovements_MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "MovementID",
                principalSchema: "dbo",
                principalTable: "EmployeeMovements",
                principalColumn: "MovementID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
