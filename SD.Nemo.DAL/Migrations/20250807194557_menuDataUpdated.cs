using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class menuDataUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("40488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("41488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("51188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("52488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("53488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("54488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("55488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("56488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("57488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("58488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("38e2bbca-b8c8-428f-939d-03871711d808"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de778a2c-349d-4345-ba10-2e09658c4358"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "SrNo",
                value: 88);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Leave Balances", "Leave Detail", "/attendance/employee-leave-details", 30 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22144069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22244069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 21);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22344069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 22);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22444069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 23);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22544069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 24);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"),
                column: "SrNo",
                value: 89);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Type", 67 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "SrNo" },
                values: new object[] { "Movement Register", "Employee Movement", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/employee-movement", 73 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Leave Master Setting", 29 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "View Attendance By Sheet", "View Attendance By Sheet", "/employee/employeeAttendanceBysheet", 34 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"),
                column: "SrNo",
                value: 60);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"),
                column: "SrNo",
                value: 61);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Rules", 62 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Eligible Employees", 63 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Bonus", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 57 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 58 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Freeze", 64 });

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
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Leave Type Master", 28 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "List", 41 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Salary Advance", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 55 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Reimbursement Approval", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), 84 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Freeze", 39 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"),
                column: "SrNo",
                value: 36);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Defination", 37 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Slip", 38 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Salary", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 54 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Daily Summary", "Daily Summary", "/attendance/daily-summary", 32 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"),
                column: "SrNo",
                value: 66);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                column: "SrNo",
                value: 91);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 71);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 76);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "MenuName", "SrNo" },
                values: new object[] { "Leave Apply", "Leave Apply", 78 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 72);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Salary Slip", 77 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Loan apply", 81 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 75);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 70);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 85);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 87);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 86);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"),
                column: "SrNo",
                value: 40);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Reimbursement MIS", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 59 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Limit", 68 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                column: "SrNo",
                value: 90);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "ALMS", 25 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1169139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 53);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 52);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d2769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 51);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 45);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Upload Attendance By Sheet", "Upload Attendance By Sheet", "/employee/addEmployeeAttendanceBysheet", 33 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d4769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 44);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d5769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 46);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d6769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 47);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d7769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 48);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d8769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 49);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d9769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 50);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de768a2c-349d-4345-ba10-2e09658c4358"),
                column: "SrNo",
                value: 43);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de788a2c-349d-4345-ba10-2e09658c4358"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Loan", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 56 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Reimbursement Request", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), 83 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"),
                column: "MenuDisplayName",
                value: "Location");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Pay Head", 8 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Pay Head Group", 7 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"),
                column: "MenuDisplayName",
                value: "Pay Head Template");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"),
                column: "MenuDisplayName",
                value: "Relation Type");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"),
                column: "SrNo",
                value: 12);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"),
                column: "SrNo",
                value: 11);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Attendance Source", 31 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),
                column: "SrNo",
                value: 69);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Payment", 42 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),
                column: "SrNo",
                value: 14);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),
                column: "SrNo",
                value: 15);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),
                column: "SrNo",
                value: 16);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "SrNo",
                value: 17);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"),
                column: "SrNo",
                value: 18);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),
                column: "SrNo",
                value: 19);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Holiday Master", 27 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"), "View Attendance By System", "View", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employee/employeeAttendance", "Testing", 35, 1 },
                    { new Guid("8fd4abad-5d17-485a-b192-c91521820bc9"), "Disbursement", "BonusDisbursement", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), "/bonus/bonus-disbursement", "Testing", 65, 1 },
                    { new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"), "Leave Approval", "Leave Approval", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/leave-approval", "Testing", 79, 1 },
                    { new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"), "Loan Approval", "Loan Approval", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/loan/loanSupervisor", "Testing", 82, 1 },
                    { new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"), "Monthly Attendance", "Monthly Attendance", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/monthly-attendance", "Testing", 74, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("11488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("12488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee185"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("13488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee186"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("14488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("15488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee188"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("16488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee189"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("17488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("18488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("19488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("20488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee196"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("21488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("22488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("23488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("24488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("25488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22244069-4752-4c14-af1c-000beeb4f11c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("26488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22344069-4752-4c14-af1c-000beeb4f11c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("27188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22544069-4752-4c14-af1c-000beeb4f11c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("27488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22444069-4752-4c14-af1c-000beeb4f11c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("28488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("29488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("30488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("31488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("32488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("33488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("34488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("35488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("36488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("37488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("38488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("39188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("39488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("41188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d1169139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("42488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d4769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("43488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d3769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("44488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d5769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("45488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d6769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("46488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d7769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("47188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d1769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("47288b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d2769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("47388b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d9769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("47488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d8769139-c09e-4284-9083-9f79740c118a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("48488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("49488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("50488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("51288b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("de788a2c-349d-4345-ba10-2e09658c4358"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("51488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("de768a2c-349d-4345-ba10-2e09658c4358"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("59488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("60488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("61488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("62488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("63488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("64488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("65488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("66488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("67488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("68488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("69488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("70488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("71488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("72488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("73488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("75488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("76488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("77488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("78488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("79488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d3d6b137-8187-4841-8825-c0536965c55e"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("80488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("81488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("82488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("83488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("84488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("85488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("86488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91288b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91388b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91589b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91589b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91688b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91788b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91888b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91988b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("92088b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("92188b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Role",
                columns: new[] { "RoleID", "Remarks", "RoleDisplayName", "RoleName", "Status" },
                values: new object[,]
                {
                    { new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "Testing", "Manager", "Manager", 1 },
                    { new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "Testing", "Employee", "Employee", 1 }
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74488b66-6c5b-46fe-f2d3-08dd49ca0c67"),
                column: "MenuID",
                value: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("34588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd4abad-5d17-485a-b192-c91521820bc9"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("34588b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8fd4abad-5d17-485a-b192-c91521820bc9"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("67488b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("69488b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("69488b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("74488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91188b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91188b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91288b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91288b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91388b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91388b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c87"), new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c97"), new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c87"), new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c97"), new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c87"), new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c97"), new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91488b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b76-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91588b76-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b76-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91588b76-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91589b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91589b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91688b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91688b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91788b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91788b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91888b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91888b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91988b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91988b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("92088b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("92088b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("92188b66-8c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("92188b66-9c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("11488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("12488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("13488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("14488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("15488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("16488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("17488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("18488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("19488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("20488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("21488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("22488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("23488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("24488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("25488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("26488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("27188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("27488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("28488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("29488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("30488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("31488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("32488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("33488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("34488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("34588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("34588b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("35488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("36488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("37488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("38488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("39188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("39488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("41188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("42488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("43488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("44488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("45488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("46488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47288b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47388b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("48488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("49488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("50488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("51288b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("51488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("59488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("60488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("61488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("62488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("63488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("64488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("65488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("66488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("67488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("67488b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("68488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("69488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("69488b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("69488b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("70488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("71488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("72488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("73488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("75488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("76488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("77488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("78488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("79488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("80488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("81488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("82488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("83488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("84488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("85488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("86488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91188b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91188b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91288b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91288b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91288b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91388b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91388b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91388b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c87"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c97"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c87"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-7c5b-46fe-f2d3-08dd49ca0c97"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c87"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-8c5b-46fe-f2d3-08dd49ca0c97"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b76-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b76-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b76-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b76-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91589b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91589b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91589b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91589b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91688b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91688b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91688b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91788b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91788b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91788b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91888b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91888b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91888b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91988b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91988b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91988b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92188b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92188b66-8c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92188b66-9c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd4abad-5d17-485a-b192-c91521820bc9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a84b7bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Role",
                keyColumn: "RoleID",
                keyValue: new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Role",
                keyColumn: "RoleID",
                keyValue: new Guid("14488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "SrNo",
                value: 66);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "Upload", "Upload", "/employee/addEmployeeAttendance", 79 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22144069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 14);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22244069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 15);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22344069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 16);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22444069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 17);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22544069-4752-4c14-af1c-000beeb4f11c"),
                column: "SrNo",
                value: 18);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"),
                column: "SrNo",
                value: 67);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("4a7c9836-103d-4f48-ae19-b5d0cc4ce313"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Reimberment Type", 73 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "SrNo" },
                values: new object[] { "SourceMaster", "SourceMaster", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/source-master", 81 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "LeaveMasterSetting", 85 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "SupervisorAttendanceDashboard", "SupervisorAttendanceDashboard", "/attendance/supervisor-attedance-leave-dashboard", 87 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"),
                column: "SrNo",
                value: 19);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc4"),
                column: "SrNo",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc5"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "BonusRules", 21 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc6"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Employee Eligibility", 22 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Management Bonus Report", new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), 23 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("8fd3abad-5d17-485a-b192-c91521820bc3"), 24 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc9"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Bonus Freeze", 25 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("904bb248-7963-449e-9eb6-d8dfbec79e8e"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "View", "View", "/employee/employeeAttendance", 78 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-433c-9c0e-4910570765da"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "LeaveMaster", 84 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("934d66ea-ddb6-4ccc-a416-a302951cb6ae"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "LoanList", 54 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Salary Advance Report", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), 40 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Approval", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), 74 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("95c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Salary Freeze", 30 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"),
                column: "SrNo",
                value: 26);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("97c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Salary Defination", 27 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("98c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Salary Slip", 28 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("99c848a7-e087-43ec-ad31-a67fa5904bcf"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Salary Report", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), 29 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "RegularizationMaster", "RegularizationMaster", "/attendance/regularization-list", 83 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"),
                column: "SrNo",
                value: 70);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                column: "SrNo",
                value: 68);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 89);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 90);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "MenuName", "SrNo" },
                values: new object[] { "Leave Management", "LeaveManagement", 91 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 92);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "PaySummary", 93 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Salary Advance", 94 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 95);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 88);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 96);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 97);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 98);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"),
                column: "SrNo",
                value: 53);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "MIS Report", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), 71 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Reimbersament Limit", 72 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                column: "SrNo",
                value: 69);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Attendance & Leave", 77 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1169139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 52);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 51);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d2769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 50);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 44);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath", "SrNo" },
                values: new object[] { "EmployeeAttendanceDashboard", "EmployeeAttendanceDashboard", "/attendance/employee-attedance-dashboard", 86 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d4769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 43);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d5769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 45);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d6769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 46);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d7769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 47);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d8769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 48);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d9769139-c09e-4284-9083-9f79740c118a"),
                column: "SrNo",
                value: 49);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de768a2c-349d-4345-ba10-2e09658c4358"),
                column: "SrNo",
                value: 56);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de788a2c-349d-4345-ba10-2e09658c4358"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "LoanReport", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), 58 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Request", new Guid("a02167e2-a61e-44a1-8310-e0a08a71888f"), 76 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee187"),
                column: "MenuDisplayName",
                value: "Lacation");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee190"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "PayHead", 7 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee191"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "PayHead Group", 8 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee192"),
                column: "MenuDisplayName",
                value: "PayHead Template");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee193"),
                column: "MenuDisplayName",
                value: "Nominee Type");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee194"),
                column: "SrNo",
                value: 11);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df66588c-8e38-4124-ba99-16d7ca9ee195"),
                column: "SrNo",
                value: 12);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("e53cde3a-cb5f-4bbc-972f-a3bb62cabb55"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "SourceMaster", 80 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("f310197b-f0fd-4e96-bc3d-0e3cfae31029"),
                column: "SrNo",
                value: 75);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc79a019-bd0c-45d9-907c-2c50034926bf"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "LoanPayment", 55 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"),
                column: "SrNo",
                value: 99);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247043"),
                column: "SrNo",
                value: 100);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247044"),
                column: "SrNo",
                value: 101);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "SrNo",
                value: 102);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"),
                column: "SrNo",
                value: 103);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),
                column: "SrNo",
                value: 104);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fdd6ce20-2528-466c-a0d6-4291c2e913ed"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "HolidayMaster", 82 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), "Pay", "Pay", null, "/perquisites", "Testing", 41, 1 },
                    { new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "Income Tax", "IncomeTax", null, "/investment", "Testing", 59, 1 },
                    { new Guid("de778a2c-349d-4345-ba10-2e09658c4358"), "LoanSupervisor", "Loan Supervisor", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "/loan/loanSupervisor", "Testing", 57, 1 }
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74488b66-6c5b-46fe-f2d3-08dd49ca0c67"),
                column: "MenuID",
                value: new Guid("5363ce6f-3e23-4a46-9db3-25e2ab750888"));

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"), "Investment Section", "InvestmentSection", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/investment", "Testing", 60, 1 },
                    { new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"), "Perquisite", "Perquisite", new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), "/perquisites/perquisiteHead", "Testing", 42, 1 },
                    { new Guid("38e2bbca-b8c8-428f-939d-03871711d808"), "Other Sources Of Income Head", "OtherSourcesOfIncomeHead", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeHead", "Testing", 63, 1 },
                    { new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"), "Investment Option", "InvestmentOption", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/investmentOption", "Testing", 61, 1 },
                    { new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"), "Other Sources Of Income Amount", "OtherSourcesOfIncomeAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeAmount", "Testing", 64, 1 },
                    { new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"), "Investment Amount", "InvestmentAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/itInvestmentAmount", "Testing", 62, 1 },
                    { new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"), "Other Sources Of Income Amount", "OtherSourcesOfIncomeAmount", new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), "/investment/otherSourcesOfIncomeAmount", "Testing", 65, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("40488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("2586cdc2-a5ec-4b6f-ad39-3e8751d39622"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("51188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("de778a2c-349d-4345-ba10-2e09658c4358"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("52488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("98adc918-bb66-4f65-8652-ac0c02fcc577"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("41488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("2686cdc2-a5ec-4b6f-ad39-3e8751d39622"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("53488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("0fd66e6f-2a64-468c-b5fb-6f3516e41011"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("54488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("7ca4ca7a-adde-4f79-bbb9-4a8d25396d33"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("55488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d7833f80-6e5a-4442-85fe-7b59b4d8abd6"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("56488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("38e2bbca-b8c8-428f-939d-03871711d808"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("57488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8192f58e-1f96-4c34-8068-73f68a0cf4aa"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("58488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }
    }
}
