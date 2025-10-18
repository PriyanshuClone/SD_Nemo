using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Auditemployeectc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.CreateTable(
                name: "Audit_EmployeeCTCs",
                schema: "dbo",
                columns: table => new
                {
                    AuditId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SerialNumber = table.Column<int>(type: "int", nullable: true),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyCtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_EmployeeCTCs", x => x.AuditId);
                    table.ForeignKey(
                        name: "FK_Audit_EmployeeCTCs_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Audit_EmployeeCTCs_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId");
                });

 

            migrationBuilder.CreateIndex(
                name: "IX_Audit_EmployeeCTCs_EmployeeId",
                schema: "dbo",
                table: "Audit_EmployeeCTCs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_EmployeeCTCs_PayHeadTemplateId",
                schema: "dbo",
                table: "Audit_EmployeeCTCs",
                column: "PayHeadTemplateId");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.DropTable(
                name: "Audit_EmployeeCTCs",
                schema: "dbo");

          
        }
    }
}
