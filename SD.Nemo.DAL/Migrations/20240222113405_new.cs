using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class @new : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_GuidEmployeeId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_GuidPayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePerquisites_PerquisitesHeads_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeReimbursements_ReimbursementsHeads_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReimbursementsHeads",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PerquisitesHeads",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeReimbursements",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "TReimbursementDisplayName",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "TPerquisitesDisplayName",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "DMunicipalTaxesPaid",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropColumn(
                name: "DStandardDeductionRate",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropColumn(
                name: "DOtheSourcesOfIncomeActualAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts");

            migrationBuilder.DropColumn(
                name: "DActualRentPaid",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "DRentalPeriodTo",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "DtRentalPeriodFrom",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "DActualInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "DActualPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "DDeclaredPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "TBillNo",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "TProofImage",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "DAmountChargableToTax",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "DAmountRecoveredFromEmployee",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "DValueOfPerquisitesAsPerRule",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.RenameColumn(
                name: "TReimbursementHeadName",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "ReimbursementHeadName");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "RecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "DMaximumReimbursableAmount",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "MaximumReimbursableAmount");

            migrationBuilder.RenameColumn(
                name: "GuidReimbursementsHeadId",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "RecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "TPerquisitesHeadName",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "RecordUpdatedOn");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "RecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "GuidPerquisitesHeadId",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "RecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "TAddress",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "GuidUtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "UtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "ItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "GuidItRentalIncomeId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "ItRentalIncomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItRentalIncomes_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "IX_ItRentalIncomes_ItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "DOtheSourcesOfIncomeDeclaredAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                newName: "OtheSourcesOfIncomeDeclaredAmount");

            migrationBuilder.RenameColumn(
                name: "TInvestmentSectionName",
                schema: "dbo",
                table: "ItInvestmentSections",
                newName: "InvestmentSectionName");

            migrationBuilder.RenameColumn(
                name: "TInvestmentName",
                schema: "dbo",
                table: "ItInvestmentOptions",
                newName: "InvestmentName");

            migrationBuilder.RenameColumn(
                name: "TLandlordPan",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "RentalPeriodTo");

            migrationBuilder.RenameColumn(
                name: "TLandlordName",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "RentalPeriodFrom");

            migrationBuilder.RenameColumn(
                name: "TAddress",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "LandlordPan");

            migrationBuilder.RenameColumn(
                name: "GuidUtilityFinancialYearId",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "UtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "DDeclaredRentPerMonth",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "DeclaredRentPerMonth");

            migrationBuilder.RenameColumn(
                name: "BMetroOrNonMetroCity",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "MetroOrNonMetroCity");

            migrationBuilder.RenameColumn(
                name: "GuidItHouseRentId",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "ItHouseRentId");

            migrationBuilder.RenameColumn(
                name: "TLenderPan",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "LenderPan");

            migrationBuilder.RenameColumn(
                name: "TLenderName",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "LenderName");

            migrationBuilder.RenameColumn(
                name: "GuidUtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "UtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "DDeclaredInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "DeclaredPrincipalPaid");

            migrationBuilder.RenameColumn(
                name: "BIsPropertySelfOccupied",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "IsPropertySelfOccupied");

            migrationBuilder.RenameColumn(
                name: "GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "ItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "ReimbursementsHeadId");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "RecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "DReimbursementAmount",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "ReimbursementAmount");

            migrationBuilder.RenameColumn(
                name: "GuidEmployeeReimbursementsId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "RecordInsertedBy");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeReimbursements_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "IX_EmployeeReimbursements_ReimbursementsHeadId");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "RecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "RecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "GuidPerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "PerquisitesHeadId");

            migrationBuilder.RenameColumn(
                name: "GuidPerquisitesCalculationId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "EmployeePerquisiteId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeePerquisites_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "IX_EmployeePerquisites_PerquisitesHeadId");

            migrationBuilder.RenameColumn(
                name: "GuidPayHeadDeductionId",
                table: "EmployeeEsiDetails",
                newName: "PayHeadDeductionId");

            migrationBuilder.RenameColumn(
                name: "GuidEmployeeId",
                table: "EmployeeEsiDetails",
                newName: "EmployeeId");

            migrationBuilder.RenameColumn(
                name: "BIncludeEsiEmployerContributionInCtcOverruleCompanyValue",
                table: "EmployeeEsiDetails",
                newName: "IncludeEsiEmployerContributionInCtcOverruleCompanyValue");

            migrationBuilder.RenameColumn(
                name: "GuidEmployeeEsiDetailId",
                table: "EmployeeEsiDetails",
                newName: "EmployeeEsiDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeEsiDetails_GuidPayHeadDeductionId",
                table: "EmployeeEsiDetails",
                newName: "IX_EmployeeEsiDetails_PayHeadDeductionId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeEsiDetails_GuidEmployeeId",
                table: "EmployeeEsiDetails",
                newName: "IX_EmployeeEsiDetails_EmployeeId");

            migrationBuilder.AddColumn<Guid>(
                name: "ReimbursementsHeadId",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReimbursementDisplayName",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "PfsalaryLimit",
                schema: "dbo",
                table: "Pfrules",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PerquisitesHeadId",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PerquisitesDisplayName",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PerquisitesHeadName",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "MunicipalTaxesPaid",
                schema: "dbo",
                table: "ItRentalIncomes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StandardDeductionRate",
                schema: "dbo",
                table: "ItRentalIncomes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtheSourcesOfIncomeActualAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "ActualInvestmentAmount",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ActualEligibleForDeduction",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ActualRentPaid",
                schema: "dbo",
                table: "ItHouseRents",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "dbo",
                table: "ItHouseRents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LandlordName",
                schema: "dbo",
                table: "ItHouseRents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ActualInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ActualPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DeclaredInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeReimbursementId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "BillNo",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProofImage",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "AmountChargableToTax",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountRecoveredFromEmployee",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ValueOfPerquisitesAsPerRule",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "DateOfLeave",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "EmployeeGratuities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "EmployeeGratuities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "EmployeeGratuities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "EmployeeGratuities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReimbursementsHeads",
                schema: "dbo",
                table: "ReimbursementsHeads",
                column: "ReimbursementsHeadId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PerquisitesHeads",
                schema: "dbo",
                table: "PerquisitesHeads",
                column: "PerquisitesHeadId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeReimbursements",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "EmployeeReimbursementId");

            migrationBuilder.CreateTable(
                name: "BonusRules",
                schema: "dbo",
                columns: table => new
                {
                    BonusRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusRuleLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BonusRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusRules", x => x.BonusRuleId);
                    table.ForeignKey(
                        name: "FK_BonusRules_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItRentalIncomes_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHomeLoanRepayments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_PayHeadId",
                schema: "dbo",
                table: "BonusRules",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_EmployeeId",
                table: "EmployeeEsiDetails",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePerquisites_PerquisitesHeads_PerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "PerquisitesHeadId",
                principalSchema: "dbo",
                principalTable: "PerquisitesHeads",
                principalColumn: "PerquisitesHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeReimbursements_ReimbursementsHeads_ReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "ReimbursementsHeadId",
                principalSchema: "dbo",
                principalTable: "ReimbursementsHeads",
                principalColumn: "ReimbursementsHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItHomeLoanRepayments_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "ItHomeLoanRepaymentId",
                principalSchema: "dbo",
                principalTable: "ItHomeLoanRepayments",
                principalColumn: "ItHomeLoanRepaymentId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_ItRentalIncomes_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_EmployeeId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_PayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePerquisites_PerquisitesHeads_PerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeReimbursements_ReimbursementsHeads_ReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropForeignKey(
                name: "FK_ItHomeLoanRepayments_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItRentalIncomes_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropTable(
                name: "BonusRules",
                schema: "dbo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReimbursementsHeads",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PerquisitesHeads",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropIndex(
                name: "IX_ItRentalIncomes_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropIndex(
                name: "IX_ItHomeLoanRepayments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeReimbursements",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "ReimbursementsHeadId",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "ReimbursementDisplayName",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "PerquisitesHeadId",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "PerquisitesDisplayName",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "PerquisitesHeadName",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "MunicipalTaxesPaid",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropColumn(
                name: "StandardDeductionRate",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropColumn(
                name: "OtheSourcesOfIncomeActualAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts");

            migrationBuilder.DropColumn(
                name: "ActualRentPaid",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "LandlordName",
                schema: "dbo",
                table: "ItHouseRents");

            migrationBuilder.DropColumn(
                name: "ActualInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "ActualPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "DeclaredInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments");

            migrationBuilder.DropColumn(
                name: "EmployeeReimbursementId",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "BillNo",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "ProofImage",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "AmountChargableToTax",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "AmountRecoveredFromEmployee",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "ValueOfPerquisitesAsPerRule",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "EmployeeGratuities");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "EmployeeGratuities");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "EmployeeGratuities");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "EmployeeGratuities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "EmployeeAllowedLeaves");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "EmployeeAllowedLeaves");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "EmployeeAllowedLeaves");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "EmployeeAllowedLeaves");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "ReimbursementHeadName",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "TReimbursementHeadName");

            migrationBuilder.RenameColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "GuidReimbursementsHeadId");

            migrationBuilder.RenameColumn(
                name: "MaximumReimbursableAmount",
                schema: "dbo",
                table: "ReimbursementsHeads",
                newName: "DMaximumReimbursableAmount");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "TPerquisitesHeadName");

            migrationBuilder.RenameColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                newName: "GuidPerquisitesHeadId");

            migrationBuilder.RenameColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "GuidUtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "GuidItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "Address",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "TAddress");

            migrationBuilder.RenameColumn(
                name: "ItRentalIncomeId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "GuidItRentalIncomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItRentalIncomes_ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                newName: "IX_ItRentalIncomes_GuidItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "OtheSourcesOfIncomeDeclaredAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                newName: "DOtheSourcesOfIncomeDeclaredAmount");

            migrationBuilder.RenameColumn(
                name: "InvestmentSectionName",
                schema: "dbo",
                table: "ItInvestmentSections",
                newName: "TInvestmentSectionName");

            migrationBuilder.RenameColumn(
                name: "InvestmentName",
                schema: "dbo",
                table: "ItInvestmentOptions",
                newName: "TInvestmentName");

            migrationBuilder.RenameColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "GuidUtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "RentalPeriodTo",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "TLandlordPan");

            migrationBuilder.RenameColumn(
                name: "RentalPeriodFrom",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "TLandlordName");

            migrationBuilder.RenameColumn(
                name: "MetroOrNonMetroCity",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "BMetroOrNonMetroCity");

            migrationBuilder.RenameColumn(
                name: "LandlordPan",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "TAddress");

            migrationBuilder.RenameColumn(
                name: "DeclaredRentPerMonth",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "DDeclaredRentPerMonth");

            migrationBuilder.RenameColumn(
                name: "ItHouseRentId",
                schema: "dbo",
                table: "ItHouseRents",
                newName: "GuidItHouseRentId");

            migrationBuilder.RenameColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "GuidUtilityFinancialYearId");

            migrationBuilder.RenameColumn(
                name: "LenderPan",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "TLenderPan");

            migrationBuilder.RenameColumn(
                name: "LenderName",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "TLenderName");

            migrationBuilder.RenameColumn(
                name: "IsPropertySelfOccupied",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "BIsPropertySelfOccupied");

            migrationBuilder.RenameColumn(
                name: "DeclaredPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "DDeclaredInterestPaid");

            migrationBuilder.RenameColumn(
                name: "ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                newName: "GuidItHomeLoanRepaymentId");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "ReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "GuidReimbursementsHeadId");

            migrationBuilder.RenameColumn(
                name: "ReimbursementAmount",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "DReimbursementAmount");

            migrationBuilder.RenameColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "GuidEmployeeReimbursementsId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeReimbursements_ReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                newName: "IX_EmployeeReimbursements_GuidReimbursementsHeadId");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "GuidRecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "PerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "GuidPerquisitesHeadId");

            migrationBuilder.RenameColumn(
                name: "EmployeePerquisiteId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "GuidPerquisitesCalculationId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeePerquisites_PerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                newName: "IX_EmployeePerquisites_GuidPerquisitesHeadId");

            migrationBuilder.RenameColumn(
                name: "PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                newName: "GuidPayHeadDeductionId");

            migrationBuilder.RenameColumn(
                name: "IncludeEsiEmployerContributionInCtcOverruleCompanyValue",
                table: "EmployeeEsiDetails",
                newName: "BIncludeEsiEmployerContributionInCtcOverruleCompanyValue");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "EmployeeEsiDetails",
                newName: "GuidEmployeeId");

            migrationBuilder.RenameColumn(
                name: "EmployeeEsiDetailId",
                table: "EmployeeEsiDetails",
                newName: "GuidEmployeeEsiDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeEsiDetails_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                newName: "IX_EmployeeEsiDetails_GuidPayHeadDeductionId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeEsiDetails_EmployeeId",
                table: "EmployeeEsiDetails",
                newName: "IX_EmployeeEsiDetails_GuidEmployeeId");

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TReimbursementDisplayName",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PfsalaryLimit",
                schema: "dbo",
                table: "Pfrules",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TPerquisitesDisplayName",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DMunicipalTaxesPaid",
                schema: "dbo",
                table: "ItRentalIncomes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DStandardDeductionRate",
                schema: "dbo",
                table: "ItRentalIncomes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DOtheSourcesOfIncomeActualAmount",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ActualInvestmentAmount",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ActualEligibleForDeduction",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "DActualRentPaid",
                schema: "dbo",
                table: "ItHouseRents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DRentalPeriodTo",
                schema: "dbo",
                table: "ItHouseRents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRentalPeriodFrom",
                schema: "dbo",
                table: "ItHouseRents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "DActualInterestPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DActualPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DDeclaredPrincipalPaid",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBillNo",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TProofImage",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DAmountChargableToTax",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DAmountRecoveredFromEmployee",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DValueOfPerquisitesAsPerRule",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfLeave",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReimbursementsHeads",
                schema: "dbo",
                table: "ReimbursementsHeads",
                column: "GuidReimbursementsHeadId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PerquisitesHeads",
                schema: "dbo",
                table: "PerquisitesHeads",
                column: "GuidPerquisitesHeadId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeReimbursements",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "GuidEmployeeReimbursementsId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_GuidEmployeeId",
                table: "EmployeeEsiDetails",
                column: "GuidEmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeductions_GuidPayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "GuidPayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDeductions",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePerquisites_PerquisitesHeads_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "GuidPerquisitesHeadId",
                principalSchema: "dbo",
                principalTable: "PerquisitesHeads",
                principalColumn: "GuidPerquisitesHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeReimbursements_ReimbursementsHeads_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "GuidReimbursementsHeadId",
                principalSchema: "dbo",
                principalTable: "ReimbursementsHeads",
                principalColumn: "GuidReimbursementsHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "GuidItHomeLoanRepaymentId",
                principalSchema: "dbo",
                principalTable: "ItHomeLoanRepayments",
                principalColumn: "GuidItHomeLoanRepaymentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
