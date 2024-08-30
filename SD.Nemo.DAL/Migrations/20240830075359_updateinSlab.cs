using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class updateinSlab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PayHeadSlabDisplayName",
                schema: "dbo",
                table: "PayHeadSlabs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayHeadSlabName",
                schema: "dbo",
                table: "PayHeadSlabs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadSlabs_PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs",
                column: "PayHeadDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadSlabs_PayHeadDetails_PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs",
                column: "PayHeadDetailId",
                principalSchema: "dbo",
                principalTable: "PayHeadDetails",
                principalColumn: "PayHeadDetailId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadSlabs_PayHeadDetails_PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadSlabs_PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropColumn(
                name: "PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropColumn(
                name: "PayHeadSlabDisplayName",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropColumn(
                name: "PayHeadSlabName",
                schema: "dbo",
                table: "PayHeadSlabs");
        }
    }
}
