using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveColumn_BonusRule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "BonusRate",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "BonusRules");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BonusRate",
                schema: "dbo",
                table: "BonusRules",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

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
    }
}
