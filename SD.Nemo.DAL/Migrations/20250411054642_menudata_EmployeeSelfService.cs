using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class menudata_EmployeeSelfService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "Employee Self Service", "EmployeeSelfService", null, "/employeeSelfService", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[,]
                {
                    { new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"), "Dashboard", "Dashboard", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/dashboard", "Testing", 1 },
                    { new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"), "My Profile", "MyProfile", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/addEmployeeProfileInfo", "Testing", 1 },
                    { new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"), "Leave Management", "LeaveManagement", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/leave-management", "Testing", 1 },
                    { new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"), "Attendance", "Attendance", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/attendance", "Testing", 1 },
                    { new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"), "PaySummary", "PaySummary", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/salary&Tax", "Testing", 1 },
                    { new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"), "Salary Advance", "SalaryAdvance", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/salaryAdvance", "Testing", 1 },
                    { new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"), "Employee Directory", "EmployeeDirectory", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/directory", "Testing", 1 },
                    { new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"), "Documents", "Documents", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/documents", "Testing", 1 },
                    { new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), "Settings", "Settings", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/settings", "Testing", 1 },
                    { new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"), "Help", "Help", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employeeSelfService/help", "Testing", 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("91188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("91288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91388b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91688b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91788b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91888b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91988b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92088b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91288b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91388b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91688b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91788b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91888b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91988b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a82b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a84b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a85b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a87b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"));
        }
    }
}
