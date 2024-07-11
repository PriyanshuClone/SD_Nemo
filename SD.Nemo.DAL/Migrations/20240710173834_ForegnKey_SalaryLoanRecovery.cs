using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ForegnKey_SalaryLoanRecovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SalaryLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries",
                column: "EmployeeLoanRecoveryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryLoanRecoveries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries",
                column: "EmployeeLoanRecoveryId",
                principalSchema: "dbo",
                principalTable: "EmployeeLoanRecoveries",
                principalColumn: "EmployeeLoanRecoveryId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalaryLoanRecoveries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries");

            migrationBuilder.DropIndex(
                name: "IX_SalaryLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "SalaryLoanRecoveries");
        }
    }
}
