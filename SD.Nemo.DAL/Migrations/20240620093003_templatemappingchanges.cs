using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class templatemappingchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.AlterColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.AlterColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId");
        }
    }
}
