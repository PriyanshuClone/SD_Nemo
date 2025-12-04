using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedESIRuleMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("929e181f-7cb1-833c-9c0e-4910570765da"), "ESI Rule", "ESIRule", new Guid("df66588c-8e38-4124-ba99-16d7ca9ee184"), "/master/esiCalculationMonthLimit", "Testing", 115, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("86488b66-6c5b-46fe-f2d3-08dd49ca0c69"), new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("86488b66-7c5b-46fe-f2d3-08dd49ca0c69"), new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c68"), new Guid("929e181f-7cb1-833c-9c0e-4910570765da"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c69"), new Guid("929e181f-7cb1-833c-9c0e-4910570765da"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c68"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c69"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("86488b66-6c5b-46fe-f2d3-08dd49ca0c69"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("86488b66-7c5b-46fe-f2d3-08dd49ca0c69"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-833c-9c0e-4910570765da"));
        }
    }
}
