using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class loan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLoanRecoveries_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.RenameColumn(
                name: "InstallmentDue",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                newName: "InstallmentAmountDue");

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "Loans",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<decimal>(
                name: "InstallmentAmount",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateofPayment",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EMIEnddate",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EMIStartdate",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Remarks",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_PayHeadId",
                schema: "dbo",
                table: "Loans",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_PayHeads_PayHeadId",
                schema: "dbo",
                table: "Loans",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_PayHeads_PayHeadId",
                schema: "dbo",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_PayHeadId",
                schema: "dbo",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "Balance",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "DateofPayment",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "EMIEnddate",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "EMIStartdate",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.DropColumn(
                name: "Remarks",
                schema: "dbo",
                table: "EmployeeLoanPayments");

            migrationBuilder.RenameColumn(
                name: "InstallmentAmountDue",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                newName: "InstallmentDue");

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<decimal>(
                name: "InstallmentAmount",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDetails",
                principalColumn: "PayHeadDetailId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
