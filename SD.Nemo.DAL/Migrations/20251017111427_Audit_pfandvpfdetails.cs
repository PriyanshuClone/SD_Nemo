using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Audit_pfandvpfdetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audit_Employeepfdetails",
                schema: "dbo",
                columns: table => new
                {
                    Audit_EmployeepfdetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeePfApplicable = table.Column<bool>(type: "bit", nullable: false),
                    EmployeePfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludeEdliInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfAdminChargesInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfEmployerContributionInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    PfCalculationOn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PfOverridableEmployee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerContributionCalculate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeContributionCalculate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_Employeepfdetails", x => x.Audit_EmployeepfdetailID);
                    table.ForeignKey(
                        name: "FK_Audit_Employeepfdetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Audit_Employeevpfdetails",
                schema: "dbo",
                columns: table => new
                {
                    Employeevpfdetailid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeVpfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeVpfFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeVpfAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeVpfPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_Employeevpfdetails", x => x.Employeevpfdetailid);
                    table.ForeignKey(
                        name: "FK_Audit_Employeevpfdetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Audit_Employeepfdetails_EmployeeId",
                schema: "dbo",
                table: "Audit_Employeepfdetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Audit_Employeevpfdetails_EmployeeId",
                schema: "dbo",
                table: "Audit_Employeevpfdetails",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Audit_Employeepfdetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Audit_Employeevpfdetails",
                schema: "dbo");
        }
    }
}
