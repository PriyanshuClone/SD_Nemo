using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddTblEmployeeAttendanceSource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BiometricCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.CreateTable(
                name: "EmployeeAttendanceSources",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAttendanceSouceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BiometricCode = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAttendanceSources", x => x.EmployeeAttendanceSouceId);
                });


            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuPath",
                value: "/employee/dashboardOnboarding");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 103);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 104);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 105);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 106);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 107);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 108);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 109);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("22844069-4752-4c14-af1c-000beeb4f11c"), "Biometric Allocation", "BiometricAllocation", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/employee/employeeBiometric", "Testing", 101, 1 });

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeAttendanceSources",
                schema: "dbo");

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22844069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.AddColumn<int>(
                name: "BiometricCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"),
                column: "MenuPath",
                value: "/employee/employeeOnboardingRequest");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 101);
        }
    }
}
