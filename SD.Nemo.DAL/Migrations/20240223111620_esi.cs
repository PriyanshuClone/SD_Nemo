using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class esi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeduction_PayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeEsiDetails_PayHeadDeductionId",
                table: "EmployeeEsiDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadDeductionId",
                table: "EmployeeEsiDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEsiDetails_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEsiDetails_PayHeadDeduction_PayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
