using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Slabkey_Calculation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations",
                type: "uniqueidentifier",
                nullable: true,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadCalculations_PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "PayHeadSlabId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "PayHeadSlabId",
                principalSchema: "dbo",
                principalTable: "PayHeadSlabs",
                principalColumn: "PayHeadSlabId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
        }
    }
}
