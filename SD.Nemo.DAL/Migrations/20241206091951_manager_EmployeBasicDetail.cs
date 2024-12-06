using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class manager_EmployeBasicDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "ManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_EmployeeBasicDetailes_ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "ManagerId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_EmployeeBasicDetailes_ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
