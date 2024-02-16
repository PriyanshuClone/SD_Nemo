using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class basifk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
