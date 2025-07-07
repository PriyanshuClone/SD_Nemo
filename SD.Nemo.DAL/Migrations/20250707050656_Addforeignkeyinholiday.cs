using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addforeignkeyinholiday : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_HolidayMasters_CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_HolidayMasters_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HolidayMasters_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters");

            migrationBuilder.DropIndex(
                name: "IX_HolidayMasters_CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "HolidayMasters");
        }
    }
}
