using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.AddColumn<Guid>(
                name: "LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanPayments_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                column: "LoansLoanId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanPayments_Loans_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                column: "LoansLoanId",
                principalSchema: "dbo",
                principalTable: "Loans",
                principalColumn: "LoanId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanPayments_Loans_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLoanPayments_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropColumn(
                name: "LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId");
        }
    }
}
