using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ForegnKeyBankDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeBankDetailes",
                principalColumn: "EmployeeBankDetailId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");
        }
    }
}
