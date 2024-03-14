using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class CompanyGroupforignkey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "CompanyGroups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "CompanyGroups",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "CompanyGroups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "CompanyGroups",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId",
                principalSchema: "dbo",
                principalTable: "CompanyGroups",
                principalColumn: "CompanyGroupId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropColumn(
                name: "CompanyGroupId",
                schema: "dbo",
                table: "Companies");
        }
    }
}
