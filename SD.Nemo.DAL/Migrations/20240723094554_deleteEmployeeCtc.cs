using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deleteEmployeeCtc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "PayHeadTemplateId",
                principalSchema: "dbo",
                principalTable: "PayHeadTemplates",
                principalColumn: "PayHeadTemplateId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
