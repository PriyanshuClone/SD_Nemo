using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class SalarySummary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PayHeadGroups_PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeadGroupMappings");

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"));

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "SalarySummaries",
                schema: "dbo",
                columns: table => new
                {
                    SalarySummaryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalaryYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalFixedSalaryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalGrossSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDeductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalNetSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalEarnedSalaryAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalEmployeesProcessed = table.Column<int>(type: "int", nullable: false),
                    PayRunDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalarySummaries", x => x.SalarySummaryId);
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                column: "MenuPath",
                value: "/bonus/bonus-report");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-833c-9c0e-4910570765da"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "ESI Contribution Period", "ESIContributionPeriod" });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                columns: new[] { "PayHeadGroupId", "CompanyBranchId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalarySummaries",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings");

            migrationBuilder.AlterColumn<string>(
                name: "PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                column: "MenuPath",
                value: "/bonus/management-bonus-report");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-833c-9c0e-4910570765da"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "ESI Rule", "ESIRule" });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"), "Statutory Bonus", "StatutoryBonus", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/bonus/statutory-bonus-report", "Testing", 59, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroups_PayHeadGroupName",
                schema: "dbo",
                table: "PayHeadGroups",
                column: "PayHeadGroupName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "PayHeadGroupId");
        }
    }
}
