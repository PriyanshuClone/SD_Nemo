using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheadtemplatedetailForegnKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }
    }
}
