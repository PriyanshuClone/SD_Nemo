using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class taxnewchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_CompanyTaxDeductors_CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyTaxDeductors_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyTaxDeductors_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors");

            migrationBuilder.DropIndex(
                name: "IX_CompanyTaxDeductors_CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors");

            migrationBuilder.AddColumn<Guid>(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors",
                type: "uniqueidentifier",
                nullable: true);
        }
    }
}
