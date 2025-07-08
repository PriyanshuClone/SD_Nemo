using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changesinpayheadgroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroups_CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups",
                column: "CompanyBranchID");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadGroups_CompanyBranches_CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups",
                column: "CompanyBranchID",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadGroups_CompanyBranches_CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadGroups_CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups");

            migrationBuilder.DropColumn(
                name: "CompanyBranchID",
                schema: "dbo",
                table: "PayHeadGroups");
        }
    }
}
