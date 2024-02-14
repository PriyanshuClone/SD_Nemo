using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class it : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblEmployeePerquisites",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblEmployeeReimbursements",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblPerquisitesHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblReimbursementsHeads",
                schema: "dbo");

            migrationBuilder.CreateTable(
                name: "ItHomeLoanRepayments",
                schema: "dbo",
                columns: table => new
                {
                    GuidItHomeLoanRepaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidUtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DDeclaredPrincipalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DActualPrincipalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DDeclaredInterestPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DActualInterestPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TLenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TLenderPan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BIsPropertySelfOccupied = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItHomeLoanRepayments", x => x.GuidItHomeLoanRepaymentId);
                    table.ForeignKey(
                        name: "FK_ItHomeLoanRepayments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItHouseRents",
                schema: "dbo",
                columns: table => new
                {
                    GuidItHouseRentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidUtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRentalPeriodFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DRentalPeriodTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DDeclaredRentPerMonth = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DActualRentPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TLandlordName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TLandlordPan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BMetroOrNonMetroCity = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItHouseRents", x => x.GuidItHouseRentId);
                    table.ForeignKey(
                        name: "FK_ItHouseRents_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItRentalIncomes",
                schema: "dbo",
                columns: table => new
                {
                    GuidItRentalIncomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidUtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidItHomeLoanRepaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnnualRentRecd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DMunicipalTaxesPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DStandardDeductionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItRentalIncomes", x => x.GuidItRentalIncomeId);
                    table.ForeignKey(
                        name: "FK_ItRentalIncomes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerquisitesHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TPerquisitesHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TPerquisitesDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerquisitesHeads", x => x.GuidPerquisitesHeadId);
                });

            migrationBuilder.CreateTable(
                name: "ReimbursementsHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TReimbursementHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TReimbursementDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DMaximumReimbursableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementsHeads", x => x.GuidReimbursementsHeadId);
                });

            migrationBuilder.CreateTable(
                name: "EmployeePerquisites",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DValueOfPerquisitesAsPerRule = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DAmountRecoveredFromEmployee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DAmountChargableToTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePerquisites", x => x.GuidPerquisitesCalculationId);
                    table.ForeignKey(
                        name: "FK_EmployeePerquisites_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeePerquisites_PerquisitesHeads_GuidPerquisitesHeadId",
                        column: x => x.GuidPerquisitesHeadId,
                        principalSchema: "dbo",
                        principalTable: "PerquisitesHeads",
                        principalColumn: "GuidPerquisitesHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeReimbursements",
                schema: "dbo",
                columns: table => new
                {
                    GuidEmployeeReimbursementsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DReimbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TBillNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeReimbursements", x => x.GuidEmployeeReimbursementsId);
                    table.ForeignKey(
                        name: "FK_EmployeeReimbursements_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeReimbursements_ReimbursementsHeads_GuidReimbursementsHeadId",
                        column: x => x.GuidReimbursementsHeadId,
                        principalSchema: "dbo",
                        principalTable: "ReimbursementsHeads",
                        principalColumn: "GuidReimbursementsHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePerquisites_EmployeeId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePerquisites_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "GuidPerquisitesHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeReimbursements_EmployeeId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeReimbursements_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "GuidReimbursementsHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHomeLoanRepayments_EmployeeId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHouseRents_EmployeeId",
                schema: "dbo",
                table: "ItHouseRents",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItRentalIncomes_EmployeeId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeePerquisites",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeReimbursements",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItHomeLoanRepayments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItHouseRents",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItRentalIncomes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PerquisitesHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReimbursementsHeads",
                schema: "dbo");

            migrationBuilder.CreateTable(
                name: "TblPerquisitesHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    TPerquisitesDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TPerquisitesHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblPerquisitesHeads", x => x.GuidPerquisitesHeadId);
                });

            migrationBuilder.CreateTable(
                name: "TblReimbursementsHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DMaximumReimbursableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    TReimbursementDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TReimbursementHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblReimbursementsHeads", x => x.GuidReimbursementsHeadId);
                });

            migrationBuilder.CreateTable(
                name: "TblEmployeePerquisites",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DAmountChargableToTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DAmountRecoveredFromEmployee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DValueOfPerquisitesAsPerRule = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeePerquisites", x => x.GuidPerquisitesCalculationId);
                    table.ForeignKey(
                        name: "FK_TblEmployeePerquisites_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TblEmployeePerquisites_TblPerquisitesHeads_GuidPerquisitesHeadId",
                        column: x => x.GuidPerquisitesHeadId,
                        principalSchema: "dbo",
                        principalTable: "TblPerquisitesHeads",
                        principalColumn: "GuidPerquisitesHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TblEmployeeReimbursements",
                schema: "dbo",
                columns: table => new
                {
                    GuidEmployeeReimbursementsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DReimbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    TBillNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeeReimbursements", x => x.GuidEmployeeReimbursementsId);
                    table.ForeignKey(
                        name: "FK_TblEmployeeReimbursements_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TblEmployeeReimbursements_TblReimbursementsHeads_GuidReimbursementsHeadId",
                        column: x => x.GuidReimbursementsHeadId,
                        principalSchema: "dbo",
                        principalTable: "TblReimbursementsHeads",
                        principalColumn: "GuidReimbursementsHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeePerquisites_EmployeeId",
                schema: "dbo",
                table: "TblEmployeePerquisites",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeePerquisites_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "TblEmployeePerquisites",
                column: "GuidPerquisitesHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeReimbursements_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeReimbursements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeReimbursements_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "TblEmployeeReimbursements",
                column: "GuidReimbursementsHeadId");
        }
    }
}
