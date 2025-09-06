using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addovertimeonBoradinginmenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 100);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("22744069-4752-4c14-af1c-000beeb4f11c"), "On Boarding", "OnBoarding", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/onboarding/onboarding-request", "Testing", 99, 1 },
                    { new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"), "Shift Report", "Shift-Report", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/shift-report", "Testing", 35, 1 },
                    { new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"), "Overtime", "Overtime", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/overtime-list", "Testing", 35, 1 },
                    { new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), "OverTime Approval", "OverTimeApproval", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/overtime-approval", "Testing", 101, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("27388b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22744069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("74588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("74688b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("74788b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("27388b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74688b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74788b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22744069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e362-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 87);
        }
    }
}
