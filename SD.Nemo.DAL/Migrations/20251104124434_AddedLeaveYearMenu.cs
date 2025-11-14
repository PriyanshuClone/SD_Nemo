using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedLeaveYearMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "SrNo",
                value: 19);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),
                column: "SrNo",
                value: 114);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247048"),
                column: "SrNo",
                value: 17);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("929e181f-7cb1-433c-9c0e-4910570765da"), "Leave Year", "LeaveYear", new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247042"), "/utility/leaveYear", "Testing", 113, 1 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("929e181f-7cb1-433c-9c0e-4910570765da"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247045"),
                column: "SrNo",
                value: 17);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247047"),
                column: "SrNo",
                value: 19);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("fc8fbf4e-c455-4c9d-a8bd-1707eb247048"),
                column: "SrNo",
                value: 113);
        }
    }
}
