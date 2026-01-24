using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedEssDashboardMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "MenuName",
                value: "Attendance Dashboard");

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("a40d4470-4277-4f37-9dc8-8499408806a9"), "Employee Roles", "EmployeeRole", new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"), "/employeeSelfService/EssDashboard", "Testing", 117, 1 },
                    { new Guid("a81b9bd6-14a4-4e72-9681-a465aabb3576"), "User Management", "UserManagement", new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), "/authentication/admin/user-management", "Testing", 116, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("92088b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("61588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a40d4470-4277-4f37-9dc8-8499408806a9"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("61688b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a40d4470-4277-4f37-9dc8-8499408806a9"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92088b66-6c5b-46fe-f2d3-08dd59ca0c67"), new Guid("a81b9bd6-14a4-4e72-9681-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92088b66-6c5b-46fe-f2d3-08dd59ca0c76"), new Guid("a81b9bd6-14a4-4e72-9681-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("61588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("61688b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-6c5b-46fe-f2d3-08dd59ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92088b66-6c5b-46fe-f2d3-08dd59ca0c76"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9681-a465aabb3576"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a81b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "MenuName",
                value: "Dashboard");
        }
    }
}
