using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addedclumnbranchinpayheadtemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplates_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplates_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplates_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeadTemplates");
        }
    }
}
