using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedReguralizationMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("80488b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("80488b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                column: "SrNo",
                value: 34);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 104);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                column: "SrNo",
                value: 103);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                column: "SrNo",
                value: 105);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c76"), "Regularization Type", "RegularizationType", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/attendance/regularization-list", "Testing", 33, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c38"), new Guid("df66588c-8e38-5124-ba99-16d7ca9ee196"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c78"), new Guid("df66588c-8e38-5124-ba99-16d7ca9ee196"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("74888b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c76"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("74898b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c76"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c38"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("20488b66-6c5b-46fe-f2d3-08dd49ca0c78"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74888b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("74898b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e358-cc2d-438a-b2e6-eeb45f243c76"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4"),
                column: "SrNo",
                value: 34);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("7c410b14-e4ce-4807-94e5-f061240b0f7c"),
                column: "SrNo",
                value: 33);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e347-cc2d-438a-b2e6-eeb45f243c70"),
                column: "SrNo",
                value: 103);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("9ff760b9-d689-4595-a8d7-3ff0443ac3f9"),
                column: "SrNo",
                value: 35);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("d3d6b137-8187-4841-8825-c0536965c55e"),
                column: "SrNo",
                value: 104);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), "View Attendance By Sheet", "View Attendance By Sheet", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), "/employee/employeeAttendanceBysheet", "Testing", 105, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("80488b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("80488b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("8b35e287-cc2d-438a-b2e6-eeb45f233c70"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") });
        }
    }
}
