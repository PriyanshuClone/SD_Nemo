using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveKey_SlabFromCalculation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadCalculations_PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations");

            migrationBuilder.DropColumn(
                name: "PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
        }
    }
}
