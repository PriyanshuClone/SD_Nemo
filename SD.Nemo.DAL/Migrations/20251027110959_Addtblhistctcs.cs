using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addtblhistctcs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hist_Employeectcs",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SerialNumber = table.Column<int>(type: "int", nullable: true),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CtcAmount = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    MonthlyCtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_Employeectcs", x => x.EmployeeCtcId);
                    table.ForeignKey(
                        name: "FK_Hist_Employeectcs_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_Employeectcs_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Employeectcs_EmployeeId",
                schema: "dbo",
                table: "Hist_Employeectcs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Employeectcs_PayHeadTemplateId",
                schema: "dbo",
                table: "Hist_Employeectcs",
                column: "PayHeadTemplateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_Employeectcs",
                schema: "dbo");
        }
    }
}
