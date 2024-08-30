using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChangesinSlabRemoveKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadSlabs_PayHeadCalculations_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadSlabs");

            // Drop the index associated with the foreign key
            migrationBuilder.DropIndex(
                name: "IX_PayHeadSlabs_PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadSlabs");

            // Remove the column if you want to drop it entirely
            migrationBuilder.DropColumn(
                name: "PayHeadCalculationId",
                schema: "dbo",
                table: "PayHeadSlabs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
