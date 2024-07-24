using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deleteEmployee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId",
                principalSchema: "dbo",
                principalTable: "Designations",
                principalColumn: "DesignationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId",
                principalSchema: "dbo",
                principalTable: "Designations",
                principalColumn: "DesignationId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
