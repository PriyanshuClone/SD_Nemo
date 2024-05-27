using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheadcalculationfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.AlterColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.AlterColumn<Guid>(
                name: "CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "CustomFormulaId",
                principalSchema: "dbo",
                principalTable: "CustomFormulas",
                principalColumn: "CustomFormulaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
