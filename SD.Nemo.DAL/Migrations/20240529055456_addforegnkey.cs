using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addforegnkey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateMappingId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateMappingId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplateMappings",
                principalColumn: "PayHeadTemplateMappingId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadTemplateMappingId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }
    }
}
