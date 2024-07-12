using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveField_Recovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "InstallmentAmountDue",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "InstallmentAmountDue",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanPayementId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanPayementId",
                principalSchema: "dbo",
                principalTable: "EmployeeLoanPayments",
                principalColumn: "EmployeeLoanPayementId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
