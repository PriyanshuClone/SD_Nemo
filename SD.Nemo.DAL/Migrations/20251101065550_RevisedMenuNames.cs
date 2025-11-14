using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RevisedMenuNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "Access Rights");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Roles", 90 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Menus", 89 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "MenuDisplayName",
                value: "ESS Portal");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Map Roles", 91 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("12fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "MenuDisplayName",
                value: "User Roles And Permissions");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("494cad6f-030b-4d89-9f2a-d24025e256d3"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Role Master", 89 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a40d4470-4277-4f37-9dc8-8499408806a8"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Menu Master", 91 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "MenuDisplayName",
                value: "Employee Self Service");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("c6dd7c37-88f2-4235-8094-4e4a0b4495b8"),
                columns: new[] { "MenuDisplayName", "SrNo" },
                values: new object[] { "Menu Role", 90 });
        }
    }
}
