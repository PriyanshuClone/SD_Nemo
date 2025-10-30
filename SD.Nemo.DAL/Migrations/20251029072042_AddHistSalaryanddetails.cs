using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddHistSalaryanddetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hist_Salaries",
                schema: "dbo",
                columns: table => new
                {
                    SalaryID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalaryYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthlySalaryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlySalaryDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlySalaryNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeBankDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MinimumWagesCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_Salaries", x => x.SalaryID);
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_CompanyBranches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                        column: x => x.EmployeeAttendanceId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAttendances",
                        principalColumn: "EmployeeAttendanceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                        column: x => x.EmployeeBankDetailId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBankDetailes",
                        principalColumn: "EmployeeBankDetailId");
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_MinimumWagesCategories_MinimumWagesCategoryId",
                        column: x => x.MinimumWagesCategoryId,
                        principalSchema: "dbo",
                        principalTable: "MinimumWagesCategories",
                        principalColumn: "MinimumWagesCategoryId");
                    table.ForeignKey(
                        name: "FK_Hist_Salaries_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId");
                });

            migrationBuilder.CreateTable(
                name: "Hist_Salarydetails",
                schema: "dbo",
                columns: table => new
                {
                    SalaryDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    SalaryID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_Salarydetails", x => x.SalaryDetailId);
                    table.ForeignKey(
                        name: "FK_Hist_Salarydetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                        column: x => x.EmployeeCtcDetailId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcDetails",
                        principalColumn: "EmployeeCtcDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_Salarydetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_Salarydetails_Salaries_SalaryID",
                        column: x => x.SalaryID,
                        principalSchema: "dbo",
                        principalTable: "Salaries",
                        principalColumn: "SalaryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_BranchId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_EmployeeAttendanceId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "EmployeeAttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_EmployeeBankDetailId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "EmployeeBankDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_EmployeeId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_MinimumWagesCategoryId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "MinimumWagesCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salaries_UtilityFinancialYearId",
                schema: "dbo",
                table: "Hist_Salaries",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salarydetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Hist_Salarydetails",
                column: "EmployeeCtcDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salarydetails_PayHeadId",
                schema: "dbo",
                table: "Hist_Salarydetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_Salarydetails_SalaryID",
                schema: "dbo",
                table: "Hist_Salarydetails",
                column: "SalaryID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_Salaries",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Hist_Salarydetails",
                schema: "dbo");
        }
    }
}
