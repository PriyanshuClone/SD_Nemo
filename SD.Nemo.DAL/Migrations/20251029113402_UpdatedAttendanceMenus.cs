using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdatedAttendanceMenus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                column: "SrNo",
                value: 32);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                column: "SrNo",
                value: 31);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),
                column: "SrNo",
                value: 103);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 34);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 104);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 105);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 106);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 107);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 108);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 109);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 112);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Biometric", "Biometric", "/employee/employeeBiometric", 28 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-433c-9c0e-4910570765da"),
                column: "SrNo",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                columns: new[] { "MenuPath", "SrNo" },
                values: new object[] { "/employeeSelfService/shift-wise-attendance", 33 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-5e72-9781-a465aabb3576"),
                column: "MenuDisplayName",
                value: "Regularization Approval");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),
                column: "SrNo",
                value: 28);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("fdd6ce20-2528-466c-a0d6-4295c2e913ed"), "Policy", "Policy", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/policy", "Testing", 26, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("75488b66-6c5b-47fe-f2d3-08dd49ca0c67"), new Guid("fdd6ce20-2528-466c-a0d6-4295c2e913ed"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("75488b66-7c5b-47fe-f2d3-08dd49ca0c67"), new Guid("fdd6ce20-2528-466c-a0d6-4295c2e913ed"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("75488b66-6c5b-47fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("75488b66-7c5b-47fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fdd6ce20-2528-466c-a0d6-4295c2e913ed"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                column: "SrNo",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                column: "SrNo",
                value: 29);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),
                column: "SrNo",
                value: 34);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 35);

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

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Weekly Off Setting", "WeekOff Settings", "/attendance/attedance-module-setup-list", 26 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-433c-9c0e-4910570765da"),
                column: "SrNo",
                value: 28);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                columns: new[] { "MenuPath", "SrNo" },
                values: new object[] { "/attendance/daily-summary", 32 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-5e72-9781-a465aabb3576"),
                column: "MenuDisplayName",
                value: "Leave Approval");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                column: "SrNo",
                value: 33);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),
                column: "SrNo",
                value: 31);
        }
    }
}
