using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addCol_EmployeebankDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "BranchName",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Bank",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBankDetailes_BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "BankMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBankDetailes_BankMasters_BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "BankMasterId",
                principalSchema: "dbo",
                principalTable: "BankMasters",
                principalColumn: "BankMasterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBankDetailes_BankMasters_BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBankDetailes_BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes");

            migrationBuilder.DropColumn(
                name: "BankMasterId",
                schema: "dbo",
                table: "EmployeeBankDetailes");

            migrationBuilder.AlterColumn<string>(
                name: "BranchName",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Bank",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
