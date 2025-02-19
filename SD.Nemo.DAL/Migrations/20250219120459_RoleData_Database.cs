using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RoleData_Database : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Role",
                columns: new[] { "RoleID", "Remarks", "RoleDisplayName", "RoleName", "Status" },
                values: new object[] { new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67"), "Testing", "HR", "HR", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Role",
                columns: new[] { "RoleID", "Remarks", "RoleDisplayName", "RoleName", "Status" },
                values: new object[] { new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109"), "Testing", "Admin", "Admin", 1 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Role",
                keyColumn: "RoleID",
                keyValue: new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Role",
                keyColumn: "RoleID",
                keyValue: new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109"));
        }
    }
}
