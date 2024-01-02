using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class itPrivious : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments");

            migrationBuilder.DropIndex(
                name: "IX_ItPreviousEmployments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments");

            migrationBuilder.DropColumn(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ItPreviousEmployments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "UtilityFinancialYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "UtilityFinancialYearId",
                principalSchema: "dbo",
                principalTable: "UtilityFinancialYears",
                principalColumn: "UtilityFinancialYearId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
