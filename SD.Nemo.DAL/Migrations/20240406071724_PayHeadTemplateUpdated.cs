using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PayHeadTemplateUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId");


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadDetails_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadDetails");

            migrationBuilder.DropColumn(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadDetails");
        }
    }
}
