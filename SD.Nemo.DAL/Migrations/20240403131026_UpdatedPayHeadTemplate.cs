using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdatedPayHeadTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.AddColumn<string>(
                name: "PayHeadTemplateDescription",
                schema: "dbo",
                table: "PayHeadTemplates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadIdToCalculatePercentOn",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            //migrationBuilder.CreateTable(
            //    name: "PayHeadGroupMappings",
            //    schema: "dbo",
            //    columns: table => new
            //    {
            //        PayHeadGroupMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        PayHeadGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Status = table.Column<int>(type: "int", nullable: false)
                //},
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_PayHeadGroupMappings", x => x.PayHeadGroupMappingId);
            //        table.ForeignKey(
            //            name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
            //            column: x => x.CompanyBranchId,
            //            principalSchema: "dbo",
            //            principalTable: "CompanyBranches",
            //            principalColumn: "CompanyBranchId",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "FK_PayHeadGroupMappings_PayHeadGroups_PayHeadGroupId",
            //            column: x => x.PayHeadGroupId,
            //            principalSchema: "dbo",
            //            principalTable: "PayHeadGroups",
            //            principalColumn: "PayHeadGroupId",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_PayHeadGroupMappings_CompanyBranchId",
            //    schema: "dbo",
            //    table: "PayHeadGroupMappings",
            //    column: "CompanyBranchId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_PayHeadGroupMappings_PayHeadGroupId",
            //    schema: "dbo",
            //    table: "PayHeadGroupMappings",
            //    column: "PayHeadGroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "PayHeadGroupMappings",
            //    schema: "dbo");

            migrationBuilder.DropColumn(
                name: "PayHeadTemplateDescription",
                schema: "dbo",
                table: "PayHeadTemplates");

            migrationBuilder.DropColumn(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadIdToCalculatePercentOn",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateDetails");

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

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
