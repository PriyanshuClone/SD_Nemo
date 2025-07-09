using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Bonusdisbursement_Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BonusDisbursements",
                schema: "dbo",
                columns: table => new
                {
                    BonusDisbursementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusFreezingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DisbursementMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusDisbursements", x => x.BonusDisbursementId);
                    table.ForeignKey(
                        name: "FK_BonusDisbursements_BonusFreezings_BonusFreezingId",
                        column: x => x.BonusFreezingId,
                        principalSchema: "dbo",
                        principalTable: "BonusFreezings",
                        principalColumn: "BonusFreezingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusDisbursements_CompanyBranches_CompanyBranchID",
                        column: x => x.CompanyBranchID,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BonusDisbursements_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "dbo",
                        principalTable: "Departments",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BonusDisbursements_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BonusDisbursements_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusDisbursements_BonusFreezingId",
                schema: "dbo",
                table: "BonusDisbursements",
                column: "BonusFreezingId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusDisbursements_CompanyBranchID",
                schema: "dbo",
                table: "BonusDisbursements",
                column: "CompanyBranchID");

            migrationBuilder.CreateIndex(
                name: "IX_BonusDisbursements_DepartmentId",
                schema: "dbo",
                table: "BonusDisbursements",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusDisbursements_DesignationId",
                schema: "dbo",
                table: "BonusDisbursements",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusDisbursements_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusDisbursements",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusDisbursements",
                schema: "dbo");
        }
    }
}
