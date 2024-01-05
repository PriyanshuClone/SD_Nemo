using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class new_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeNominees_EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees",
                column: "EmployeeNomineeTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeNominees_EmployeeNomineeTypes_EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees",
                column: "EmployeeNomineeTypeId",
                principalSchema: "dbo",
                principalTable: "EmployeeNomineeTypes",
                principalColumn: "EmployeeNomineeTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeNominees_EmployeeNomineeTypes_EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeNominees_EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees");

            migrationBuilder.DropColumn(
                name: "EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees");
        }
    }
}
