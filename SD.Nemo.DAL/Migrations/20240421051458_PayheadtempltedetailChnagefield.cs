using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PayheadtempltedetailChnagefield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadCalculationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadCalculationId",
                principalSchema: "dbo",
                principalTable: "PayHeadCalculations",
                principalColumn: "PayHeadCalculationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }
    }
}
