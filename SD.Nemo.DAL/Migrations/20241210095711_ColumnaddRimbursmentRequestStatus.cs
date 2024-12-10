using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ColumnaddRimbursmentRequestStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequestStatuses_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReimbursementRequestStatuses_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReimbursementRequestStatuses_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses");

            migrationBuilder.DropIndex(
                name: "IX_ReimbursementRequestStatuses_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses");
        }
    }
}
