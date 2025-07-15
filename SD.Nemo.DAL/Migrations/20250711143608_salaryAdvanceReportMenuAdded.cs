using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class salaryAdvanceReportMenuAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"), "Salary Advance Report", "Salaryadvancereport", new Guid("96c848a7-e087-43ec-ad31-a67fa5904bcf"), "/salary/salaryadvancereport", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("39188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("39188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"));
        }
    }
}
