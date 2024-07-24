using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deletePayHeadtemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateMappings");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateMappings_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateMappings",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
