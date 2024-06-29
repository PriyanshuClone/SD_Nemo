using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removepayhead_templatedetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
