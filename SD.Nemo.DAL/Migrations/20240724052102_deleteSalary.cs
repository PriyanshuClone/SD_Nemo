using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deleteSalary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_CompanyBranches_BranchId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_CompanyBranches_BranchId",
                schema: "dbo",
                table: "Salaries",
                column: "BranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeAttendanceId",
                principalSchema: "dbo",
                principalTable: "EmployeeAttendances",
                principalColumn: "EmployeeAttendanceId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeBankDetailes",
                principalColumn: "EmployeeBankDetailId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);


            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "EmployeeCtcDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeCtcDetails",
                principalColumn: "EmployeeCtcDetailId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_CompanyBranches_BranchId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_CompanyBranches_BranchId",
                schema: "dbo",
                table: "Salaries",
                column: "BranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeAttendanceId",
                principalSchema: "dbo",
                principalTable: "EmployeeAttendances",
                principalColumn: "EmployeeAttendanceId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeBankDetailes",
                principalColumn: "EmployeeBankDetailId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "EmployeeCtcDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeCtcDetails",
                principalColumn: "EmployeeCtcDetailId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
