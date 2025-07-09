using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChnageinAddColBonuRule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BonusCalculationCelling",
                schema: "dbo",
                table: "BonusRules",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EligbiltyMaxSalaryLimit",
                schema: "dbo",
                table: "BonusRules",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumWorkingDays",
                schema: "dbo",
                table: "BonusRules",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_PayHeadId",
                schema: "dbo",
                table: "BonusRules",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_PayHeads_PayHeadId",
                schema: "dbo",
                table: "BonusRules",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_PayHeads_PayHeadId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_PayHeadId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "BonusCalculationCelling",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "EligbiltyMaxSalaryLimit",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "MinimumWorkingDays",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "BonusRules");
        }
    }
}
