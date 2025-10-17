using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Audit_Payheadtemplatedetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audit_PayHeadTemplateDetails",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadTemplateDetail_AuditId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomFormulaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_PayHeadTemplateDetails", x => x.PayHeadTemplateDetail_AuditId);
                    table.ForeignKey(
                        name: "FK_Audit_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                        column: x => x.CustomFormulaId,
                        principalSchema: "dbo",
                        principalTable: "CustomFormulas",
                        principalColumn: "CustomFormulaId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Audit_PayHeadTemplateDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Audit_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId",
                        column: x => x.PayHeadTemplateMappingId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplateMappings",
                        principalColumn: "PayHeadTemplateMappingId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Audit_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Audit_PayHeadTemplateDetails_CustomFormulaId",
                schema: "dbo",
                table: "Audit_PayHeadTemplateDetails",
                column: "CustomFormulaId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "Audit_PayHeadTemplateDetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "Audit_PayHeadTemplateDetails",
                column: "PayHeadTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_PayHeadTemplateDetails_PayHeadTemplateMappingId",
                schema: "dbo",
                table: "Audit_PayHeadTemplateDetails",
                column: "PayHeadTemplateMappingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Audit_PayHeadTemplateDetails",
                schema: "dbo");
        }
    }
}
