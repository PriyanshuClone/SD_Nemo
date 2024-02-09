using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class selfchangepfdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EsiEffectiveDate",
                schema: "dbo",
                table: "Esirules");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: "dbo",
                table: "LabourWelfares",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "EsiEffectiveDate",
                schema: "dbo",
                table: "Esirules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "EmployeePfDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeePfDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeePfApplicable = table.Column<bool>(type: "bit", nullable: false),
                    EmployeePfEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IncludeEdliInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfAdminChargesInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfEmployerContributionInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePfDetails", x => x.EmployeePfDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeePfDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeePfDetails_PayHeadDeductions_PayHeadDeductionId",
                        column: x => x.PayHeadDeductionId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadDeductions",
                        principalColumn: "PayHeadDeductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabourWelfares_CompanyId",
                schema: "dbo",
                table: "LabourWelfares",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePfDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "PayHeadDeductionId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabourWelfares_Companies_CompanyId",
                schema: "dbo",
                table: "LabourWelfares",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabourWelfares_Companies_CompanyId",
                schema: "dbo",
                table: "LabourWelfares");

            migrationBuilder.DropTable(
                name: "EmployeePfDetails",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_LabourWelfares_CompanyId",
                schema: "dbo",
                table: "LabourWelfares");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: "dbo",
                table: "LabourWelfares");

            migrationBuilder.DropColumn(
                name: "EsiEffectiveDate",
                schema: "dbo",
                table: "Esirules");

            migrationBuilder.AddColumn<DateTime>(
                name: "EsiEffectiveDate",
                schema: "dbo",
                table: "Esirules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
