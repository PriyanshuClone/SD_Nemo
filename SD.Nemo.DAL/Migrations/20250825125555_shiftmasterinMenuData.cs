using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class shiftmasterinMenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"), "Shift master", "Shift-master", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/shift-master", "Testing", 35, 1 },
                    { new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"), "Shift allocation", "Shift-allocation", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/shift-allocation", "Testing", 35, 1 },
                    { new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"), "Shift Change Requests", "Shift-Change-Requests", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/shift-change-requests", "Testing", 35, 1 },
                    { new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"), "Shift Change Approvals", "Shift-Change-Approvals", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/shift-change-approval", "Testing", 35, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("92288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92388b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92288b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92388b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"));
        }
    }
}
