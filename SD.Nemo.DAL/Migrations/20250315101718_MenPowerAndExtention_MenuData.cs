using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class MenPowerAndExtention_MenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("d2769139-c09e-4284-9083-9f79740c118a"), "Manpower", "ManpowerReport", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/payRoll/manpowerReport", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("d9769139-c09e-4284-9083-9f79740c118a"), "Extension", "ExtensionReport", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/payRoll/extensionReport", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("47288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d2769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("47388b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d9769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47288b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47388b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d2769139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d9769139-c09e-4284-9083-9f79740c118a"));
        }
    }
}
