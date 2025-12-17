using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addedshiftagain : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("92288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e357-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("92388b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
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
        }
    }
}
