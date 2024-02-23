using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeforigndededuction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeVpfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeePfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeVpfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "PayHeadDeductionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeVpfDetails_PayHeadDeduction_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "PayHeadDeductionId",
                principalTable: "PayHeadDeduction",
                principalColumn: "PayHeadDeductionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
