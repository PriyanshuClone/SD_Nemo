using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheaddetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropTable(
                name: "PayHeadDeduction");

            migrationBuilder.DropColumn(
                name: "CalculatePercentOnCtc",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "GuidPayHeadIdToCalculatePercentOn",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadAmount",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadPercent",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.RenameColumn(
                name: "PayHeadCalculationBasedOnFixedOrPercent",
                schema: "dbo",
                table: "PayHeads",
                newName: "PayHeadMaxSalaryAmountAsPerCompany");

            migrationBuilder.AddColumn<string>(
                name: "EligibilityMaxSalaryLimit",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityMinSalaryLimit",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsIncludeInCTC",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsOverrideAtCompanyLevel",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsOverrideAtEmployeeLevel",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaxSalaryAmt",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MinSalaryAmt",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PayHeadMaxAmount",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayHeadMaxSalaryAmountEmployee",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PayHeadDetails",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadCalculationBasedOnFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GuidPayHeadIdToCalculatePercentOn = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadDetails", x => x.PayHeadDetailId);
                    table.ForeignKey(
                        name: "FK_PayHeadDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeads_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadDetails",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId",
                principalSchema: "dbo",
                principalTable: "PayHeadDetails",
                principalColumn: "PayHeadDetailId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId",
                principalSchema: "dbo",
                principalTable: "PayHeadGroups",
                principalColumn: "PayHeadGroupId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropTable(
                name: "PayHeadDetails",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_PayHeads_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "EligibilityMaxSalaryLimit",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "EligibilityMinSalaryLimit",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsIncludeInCTC",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsOverrideAtCompanyLevel",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsOverrideAtEmployeeLevel",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "MaxSalaryAmt",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "MinSalaryAmt",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadMaxAmount",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadMaxSalaryAmountEmployee",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.RenameColumn(
                name: "PayHeadMaxSalaryAmountAsPerCompany",
                schema: "dbo",
                table: "PayHeads",
                newName: "PayHeadCalculationBasedOnFixedOrPercent");

            migrationBuilder.AddColumn<bool>(
                name: "CalculatePercentOnCtc",
                schema: "dbo",
                table: "PayHeads",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidPayHeadIdToCalculatePercentOn",
                schema: "dbo",
                table: "PayHeads",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PayHeadAmount",
                schema: "dbo",
                table: "PayHeads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PayHeadPercent",
                schema: "dbo",
                table: "PayHeads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PayHeadDeduction",
                columns: table => new
                {
                    PayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayHeadDeductionDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayHeadDeductionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadDeduction", x => x.PayHeadDeductionId);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
