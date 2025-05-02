using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class LoanReport_MenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("de778a2c-349d-4345-ba10-2e09658c4358"), "Loan Supervisor", "LoanSupervisor", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "/loan/loanSupervisor", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "Status" },
                values: new object[] { new Guid("de788a2c-349d-4345-ba10-2e09658c4358"), "Loan Report", "LoanReport", new Guid("adc1ec46-6c68-410a-b198-a128ab856b31"), "/loan/loanManagement", "Testing", 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("51188b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("de778a2c-349d-4345-ba10-2e09658c4358"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("51288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("de788a2c-349d-4345-ba10-2e09658c4358"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("51188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("51288b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de778a2c-349d-4345-ba10-2e09658c4358"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("de788a2c-349d-4345-ba10-2e09658c4358"));
        }
    }
}
