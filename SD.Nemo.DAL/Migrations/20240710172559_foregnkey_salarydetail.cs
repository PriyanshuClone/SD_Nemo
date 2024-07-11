using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class foregnkey_salarydetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "SalaryDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SalaryDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "EmployeeCtcDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_SalaryDetails_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "EmployeeCtcDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeCtcDetails",
                principalColumn: "EmployeeCtcDetailId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalaryDetails_EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalaryDetails_PayHeadId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeCtcDetailId",
                schema: "dbo",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "SalaryDetails");
        }
    }
}
