using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeAddreshID_Branch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_AddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranches_AddressId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "AddressId",
                schema: "dbo",
                table: "CompanyBranches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_AddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "AddressDetailes",
                principalColumn: "AddressId");
        }
    }
}
