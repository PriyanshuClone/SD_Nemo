using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class fieldadd_EmloyeeCtc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");
        }
    }
}
