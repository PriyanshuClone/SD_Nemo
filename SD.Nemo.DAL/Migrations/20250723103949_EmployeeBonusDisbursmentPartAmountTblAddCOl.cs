using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeBonusDisbursmentPartAmountTblAddCOl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBonusDisbursmentPartAmounts_BonusFreezings_BonusFreezingId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts");

            migrationBuilder.RenameColumn(
                name: "BonusFreezingId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                newName: "UtilityFinancialYearId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeBonusDisbursmentPartAmounts_BonusFreezingId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                newName: "IX_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYearId");

           

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts");

           
            migrationBuilder.RenameColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                newName: "BonusFreezingId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                newName: "IX_EmployeeBonusDisbursmentPartAmounts_BonusFreezingId");


            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBonusDisbursmentPartAmounts_BonusFreezings_BonusFreezingId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                column: "BonusFreezingId",
                principalSchema: "dbo",
                principalTable: "BonusFreezings",
                principalColumn: "BonusFreezingId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
