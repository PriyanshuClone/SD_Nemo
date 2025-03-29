using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PFAndESI_MenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("d1169139-c09e-4284-9083-9f79740c118a"), "ESI", "ESI Report", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/payRoll/esiReport", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("d1769139-c09e-4284-9083-9f79740c118a"), "PF", "PFReport", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), "/payRoll/pfReport", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("41188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d1169139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("47188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("d1769139-c09e-4284-9083-9f79740c118a"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("41188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("47188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1169139-c09e-4284-9083-9f79740c118a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d1769139-c09e-4284-9083-9f79740c118a"));
        }
    }
}
