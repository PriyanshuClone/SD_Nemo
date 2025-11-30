using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemovedCustomFormulaMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("85488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("85488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), "Custom Formula", "CustomFormula", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/payRoll/customformula", "Testing", 18, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("85488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("85488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247046"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") });
        }
    }
}
