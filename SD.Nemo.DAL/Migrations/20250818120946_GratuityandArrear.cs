using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class GratuityandArrear : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"), "Gratuity", "Gratuity", null, "/gratuity", "Testing", 92, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"), "Arrear", "Arrear", null, "/arrear", "Testing", 95, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"), "Gratuity calculator", "Gratuitycalculator", new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"), "/gratuity", "Testing", 93, 1 },
                    { new Guid("15fa1336-63f0-4ac0-8fcf-006ee1297141"), "Rules", "Rules", new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"), "/gratuity/GratuityRule", "Testing", 94, 1 },
                    { new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"), "Arrear masterr", "Arrear-master", new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"), "/arrear/arrear-master", "Testing", 96, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("10418b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("10518b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("10428b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("10438b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("15fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("10528b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10418b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10428b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10438b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10518b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10528b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("15fa1336-63f0-4ac0-8fcf-006ee1297141"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"));
        }
    }
}
