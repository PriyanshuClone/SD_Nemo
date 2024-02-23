using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removePayHeadDeduction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_PayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PayHeadDeductions",
                schema: "dbo",
                table: "PayHeadDeductions");

            migrationBuilder.RenameTable(
                name: "PayHeadDeductions",
                schema: "dbo",
                newName: "PayHeadDeduction");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PayHeadDeduction",
                table: "PayHeadDeduction",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeduction_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeduction_PayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PayHeadDeduction",
                table: "PayHeadDeduction");

            migrationBuilder.RenameTable(
                name: "PayHeadDeduction",
                newName: "PayHeadDeductions",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PayHeadDeductions",
                schema: "dbo",
                table: "PayHeadDeductions",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeductions_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
