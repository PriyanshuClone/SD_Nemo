using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class loanrecovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeLoanRecoveries",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLoanRecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeLoanPayementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfReceipt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InstallmentDue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AmountRecovered = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLoanRecoveries", x => x.EmployeeLoanRecoveryId);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId",
                        column: x => x.EmployeeLoanPayementId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeLoanPayments",
                        principalColumn: "EmployeeLoanPayementId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanRecoveries_PayHeadDeductions_PayHeadDeductionId",
                        column: x => x.PayHeadDeductionId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadDeductions",
                        principalColumn: "PayHeadDeductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanPayementId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeLoanRecoveries",
                schema: "dbo");
        }
    }
}
