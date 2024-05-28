using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class salarytabel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Salaries",
                schema: "dbo",
                columns: table => new
                {
                    SalaryID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeLoanRecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salaries", x => x.SalaryID);
                    table.ForeignKey(
                        name: "FK_Salaries_CompanyBranches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Salaries_EmployeeAttendances_EmployeeAttendanceId",
                        column: x => x.EmployeeAttendanceId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAttendances",
                        principalColumn: "EmployeeAttendanceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Salaries_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId",
                        column: x => x.EmployeeCtcDetailId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcDetails",
                        principalColumn: "EmployeeCtcDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId",
                        column: x => x.EmployeeLoanRecoveryId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeLoanRecoveries",
                        principalColumn: "EmployeeLoanRecoveryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Salaries_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_BranchId",
                schema: "dbo",
                table: "Salaries",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeAttendanceId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeAttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeCtcDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeCtcDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeId");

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Salaries",
                schema: "dbo");
        }
    }
}
