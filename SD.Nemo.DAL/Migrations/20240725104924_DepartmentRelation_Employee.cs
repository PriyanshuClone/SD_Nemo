using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class DepartmentRelation_Employee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Departments_DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DepartmentId",
                principalSchema: "dbo",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Departments_DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
