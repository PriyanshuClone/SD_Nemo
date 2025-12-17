using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addedMenusForAdminApproval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("67488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("74782b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), new Guid("13488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("74784b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("91188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c87"), new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("91488b66-6c5b-46fe-f2d3-08dd49ca0c97"), new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92588b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("92598b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("a83b4bd6-14a4-5e72-9781-a465aabb3576"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("67488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74782b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74784b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("91188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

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
                keyValue: new Guid("92588b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("92598b66-6c5b-46fe-f2d3-08dd49ca0c67"));
        }
    }
}
