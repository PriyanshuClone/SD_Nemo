using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employeeBasicDetailsUpdated2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId",
                principalSchema: "dbo",
                principalTable: "Designations",
                principalColumn: "DesignationId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropColumn(
                name: "DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
