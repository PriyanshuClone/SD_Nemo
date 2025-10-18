using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Auditemployeectcdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audit_EmployeeCtcDetails",
                schema: "dbo",
                columns: table => new
                {
                    AuditId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_EmployeeCtcDetails", x => x.AuditId);
                    table.ForeignKey(
                        name: "FK_Audit_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId",
                        column: x => x.EmployeeCtcId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcs",
                        principalColumn: "EmployeeCtcId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Audit_EmployeeCtcDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Audit_EmployeeCtcDetails_EmployeeCtcId",
                schema: "dbo",
                table: "Audit_EmployeeCtcDetails",
                column: "EmployeeCtcId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_EmployeeCtcDetails_PayHeadId",
                schema: "dbo",
                table: "Audit_EmployeeCtcDetails",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Audit_EmployeeCtcDetails",
                schema: "dbo");
        }
    }
}
