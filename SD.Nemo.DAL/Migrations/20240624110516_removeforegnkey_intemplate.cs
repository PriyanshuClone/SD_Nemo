using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeforegnkey_intemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "CustomFormulaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
