using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employeectcdetails_updated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PayHeadAmount",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "CtcDetailsId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                newName: "EmployeeCtcDetailId");

            migrationBuilder.AlterColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "PayHeadTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcs_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.RenameColumn(
                name: "Value",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                newName: "PayHeadAmount");

            migrationBuilder.RenameColumn(
                name: "EmployeeCtcDetailId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                newName: "CtcDetailsId");

            migrationBuilder.AlterColumn<Guid>(
                name: "PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");
        }
    }
}
