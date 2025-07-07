using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addforeignkeyinleavetypemaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypeMasters_CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveTypeMasters_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveTypeMasters_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropIndex(
                name: "IX_LeaveTypeMasters_CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "LeaveTypeMasters");
        }
    }
}
