using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class BonusFeezing_Tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.CreateTable(
                name: "BonusFreezings",
                schema: "dbo",
                columns: table => new
                {
                    BonusFreezingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalEmpoyees = table.Column<int>(type: "int", nullable: true),
                    TotalCTC = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalCalculatedBonus = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusPayRunDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FreezeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusFreezings", x => x.BonusFreezingId);
                    table.ForeignKey(
                        name: "FK_BonusFreezings_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusFreezings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BonusFreezings_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusFreezings_CompanyBranchId",
                schema: "dbo",
                table: "BonusFreezings",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusFreezings_CompanyId",
                schema: "dbo",
                table: "BonusFreezings",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusFreezings_UtilityFinancialYearId",
                schema: "dbo",
                table: "BonusFreezings",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusFreezings",
                schema: "dbo");

          
        }
    }
}
