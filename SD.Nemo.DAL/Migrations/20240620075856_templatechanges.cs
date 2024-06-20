using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class templatechanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateMappings_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateMappings_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.DropColumn(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");
        }
    }
}
