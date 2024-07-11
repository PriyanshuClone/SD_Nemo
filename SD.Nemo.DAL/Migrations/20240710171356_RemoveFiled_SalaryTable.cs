using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveFiled_SalaryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_PayHeads_PayHeadId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_PayHeadId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "Amount",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "Salaries");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                schema: "dbo",
                table: "Salaries",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeCtcDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeLoanRecoveryId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_PayHeadId",
                schema: "dbo",
                table: "Salaries",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeCtcDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeCtcDetails",
                principalColumn: "EmployeeCtcDetailId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeLoanRecoveryId",
                principalSchema: "dbo",
                principalTable: "EmployeeLoanRecoveries",
                principalColumn: "EmployeeLoanRecoveryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_PayHeads_PayHeadId",
                schema: "dbo",
                table: "Salaries",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
