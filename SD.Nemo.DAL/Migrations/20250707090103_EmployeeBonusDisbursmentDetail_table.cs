using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeBonusDisbursmentDetail_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "BonusDisbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "BonusDisbursements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "BonusDisbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "BonusDisbursements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "EmployeeBonusDisbursmentDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeBonusDisbursmentDetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusDisbursementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeEligibiltyDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisbursementMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBonusDisbursmentDetails", x => x.EmployeeBonusDisbursmentDetailID);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentDetails_BonusDisbursements_BonusDisbursementId",
                        column: x => x.BonusDisbursementId,
                        principalSchema: "dbo",
                        principalTable: "BonusDisbursements",
                        principalColumn: "BonusDisbursementId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentDetails_EmployeeEligibiltyDetails_EmployeeEligibiltyDetailId",
                        column: x => x.EmployeeEligibiltyDetailId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeEligibiltyDetails",
                        principalColumn: "EmployeeEligibiltyDetailId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentDetails_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentDetails_BonusDisbursementId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentDetails",
                column: "BonusDisbursementId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentDetails_EmployeeEligibiltyDetailId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentDetails",
                column: "EmployeeEligibiltyDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentDetails_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentDetails",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeBonusDisbursmentDetails",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "BonusDisbursements");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "BonusDisbursements");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "BonusDisbursements");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "BonusDisbursements");
        }
    }
}
