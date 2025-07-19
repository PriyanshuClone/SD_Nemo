using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeforeignkey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplates_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropIndex(
                name: "IX_PayHeads_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeads",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplates_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeads_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeads_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId");
        }
    }
}
