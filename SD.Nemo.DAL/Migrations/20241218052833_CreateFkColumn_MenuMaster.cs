using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class CreateFkColumn_MenuMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MenuParentId",
                schema: "dbo",
                table: "MenuMasters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuMasters_MenuParentId",
                schema: "dbo",
                table: "MenuMasters",
                column: "MenuParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuMasters_MenuMasters_MenuParentId",
                schema: "dbo",
                table: "MenuMasters",
                column: "MenuParentId",
                principalSchema: "dbo",
                principalTable: "MenuMasters",
                principalColumn: "MenuID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuMasters_MenuMasters_MenuParentId",
                schema: "dbo",
                table: "MenuMasters");

            migrationBuilder.DropIndex(
                name: "IX_MenuMasters_MenuParentId",
                schema: "dbo",
                table: "MenuMasters");

            migrationBuilder.DropColumn(
                name: "MenuParentId",
                schema: "dbo",
                table: "MenuMasters");
        }
    }
}
