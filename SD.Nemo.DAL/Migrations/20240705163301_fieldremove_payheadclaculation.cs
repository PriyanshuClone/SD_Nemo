using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class fieldremove_payheadclaculation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadCalculations_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropColumn(
                name: "CalculationType",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropColumn(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropColumn(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadCalculations");

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<string>(
                name: "CalculationType",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadCalculations_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "CustomFormulaId");


            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId");
        }
    }
}
