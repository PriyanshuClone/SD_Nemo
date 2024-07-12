using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Foregnkay_Recovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanDueId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeLoanRecoveries_EmployeeLoanDues_EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanDueId",
                principalSchema: "dbo",
                principalTable: "EmployeeLoanDues",
                principalColumn: "EmployeeLoanDueId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeLoanRecoveries_EmployeeLoanDues_EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");

            migrationBuilder.DropColumn(
                name: "EmployeeLoanDueId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries");
        }
    }
}
