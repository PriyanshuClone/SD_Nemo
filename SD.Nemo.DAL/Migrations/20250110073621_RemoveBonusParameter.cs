using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveBonusParameter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");

            migrationBuilder.DropColumn(
                name: "BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEligibiltyDetails_BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId",
                schema: "dbo",
                table: "EmployeeEligibiltyDetails",
                column: "BonusParameterId",
                principalSchema: "dbo",
                principalTable: "BonusParameters",
                principalColumn: "BonusParameterId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
