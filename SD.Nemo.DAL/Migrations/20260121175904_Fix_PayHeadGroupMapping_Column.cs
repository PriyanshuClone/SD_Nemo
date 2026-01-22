using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Fix_PayHeadGroupMapping_Column : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeads",
                type: "uniqueidentifier",
                nullable: true);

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
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropIndex(
                name: "IX_PayHeads_CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "PayHeads");
        }
    }
}
