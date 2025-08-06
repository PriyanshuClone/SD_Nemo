using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Arrear_EmployeeArrears : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArrearMasters",
                schema: "dbo",
                columns: table => new
                {
                    ArrearMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArrearMasterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArrearMasters", x => x.ArrearMasterId);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeArrears",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeArrearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArrearMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PreviousPayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentPayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CurrentEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MonthYearOFArrear = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreviousCtcAmount = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    CurrentCtcAmount = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    PreviousMonthlyCtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentMonthlyCtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreviousMonthlySalaryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreviousMonthlySalaryDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreviousMonthlySalaryNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlySalaryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlySalaryDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlySalaryNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DifferenceMonthlySalaryNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentEmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousEmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeArrears", x => x.EmployeeArrearId);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_ArrearMasters_ArrearMasterId",
                        column: x => x.ArrearMasterId,
                        principalSchema: "dbo",
                        principalTable: "ArrearMasters",
                        principalColumn: "ArrearMasterId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_EmployeeAttendances_EmployeeAttendanceId",
                        column: x => x.EmployeeAttendanceId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAttendances",
                        principalColumn: "EmployeeAttendanceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_EmployeeCtcs_CurrentEmployeeCtcId",
                        column: x => x.CurrentEmployeeCtcId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcs",
                        principalColumn: "EmployeeCtcId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_EmployeeCtcs_PreviousEmployeeCtcId",
                        column: x => x.PreviousEmployeeCtcId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcs",
                        principalColumn: "EmployeeCtcId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_PayHeadTemplates_CurrentPayHeadTemplateId",
                        column: x => x.CurrentPayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_PayHeadTemplates_PreviousPayHeadTemplateId",
                        column: x => x.PreviousPayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeArrears_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_ArrearMasterId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "ArrearMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_CurrentEmployeeCtcId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "CurrentEmployeeCtcId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_CurrentPayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "CurrentPayHeadTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_EmployeeAttendanceId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "EmployeeAttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_EmployeeId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_PreviousEmployeeCtcId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "PreviousEmployeeCtcId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_PreviousPayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "PreviousPayHeadTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeArrears",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeArrears",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ArrearMasters",
                schema: "dbo");
        }
    }
}
