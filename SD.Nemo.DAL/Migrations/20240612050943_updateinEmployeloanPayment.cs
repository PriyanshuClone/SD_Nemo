using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class updateinEmployeloanPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanPayments_Loans_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLoanPayments_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanPayments_Loans_LoansLoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                column: "LoansLoanId",
                principalSchema: "dbo",
                principalTable: "Loans",
                principalColumn: "LoanId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
