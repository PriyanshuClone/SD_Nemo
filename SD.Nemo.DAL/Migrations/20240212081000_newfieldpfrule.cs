using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class newfieldpfrule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pfrules_CompanyBranches_GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.DropIndex(
                name: "IX_Pfrules_GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.DropColumn(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: "dbo",
                table: "Pfrules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_CompanyId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pfrules_Companies_CompanyId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pfrules_Companies_CompanyId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.DropIndex(
                name: "IX_Pfrules_CompanyId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: "dbo",
                table: "Pfrules");

            migrationBuilder.AddColumn<Guid>(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "GuidCompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pfrules_CompanyBranches_GuidCompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "GuidCompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId");
        }
    }
}
