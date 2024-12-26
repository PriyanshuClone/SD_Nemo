using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ColumnChnages_MinimumWages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages",
                column: "BranchAddressDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages",
                column: "MinimumWagesCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages",
                column: "BranchAddressDetailId",
                principalSchema: "dbo",
                principalTable: "BranchAddressDetails",
                principalColumn: "BranchAddressDetailId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MinimumWages_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_MinimumWages_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages",
                column: "MinimumWagesCategoryId",
                principalSchema: "dbo",
                principalTable: "MinimumWagesCategories",
                principalColumn: "MinimumWagesCategoryId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropForeignKey(
                name: "FK_MinimumWages_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropForeignKey(
                name: "FK_MinimumWages_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropIndex(
                name: "IX_MinimumWages_BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropIndex(
                name: "IX_MinimumWages_CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropIndex(
                name: "IX_MinimumWages_MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropColumn(
                name: "BranchAddressDetailId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "MinimumWages");

            migrationBuilder.DropColumn(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "MinimumWages");
        }
    }
}
