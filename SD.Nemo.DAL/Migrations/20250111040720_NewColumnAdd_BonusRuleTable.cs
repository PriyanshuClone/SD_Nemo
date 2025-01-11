using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class NewColumnAdd_BonusRuleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BonusParameterId",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                schema: "dbo",
                table: "BonusRules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_BonusParameterId",
                schema: "dbo",
                table: "BonusRules",
                column: "BonusParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_BonusParameters_BonusParameterId",
                schema: "dbo",
                table: "BonusRules",
                column: "BonusParameterId",
                principalSchema: "dbo",
                principalTable: "BonusParameters",
                principalColumn: "BonusParameterId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_BonusParameters_BonusParameterId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_BonusParameterId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "BonusParameterId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                schema: "dbo",
                table: "BonusRules");
        }
    }
}
