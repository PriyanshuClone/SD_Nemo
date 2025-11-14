using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class UpdatedMenuOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), 79 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), 81 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Shift", new Guid("d4769139-c09e-4284-9083-9f79740c118a"), 57 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("a88b9bd6-14a4-4e72-9781-a465aabb3576"), 82 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                column: "SrNo",
                value: 58);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"),
                column: "SrNo",
                value: 59);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                column: "SrNo",
                value: 106);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 84);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 86);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 83);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 85);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 107);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 112);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 110);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),
                column: "SrNo",
                value: 108);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                column: "SrNo",
                value: 100);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e359-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), 106 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e360-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), 107 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e361-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuDisplayName", "MenuParentId", "SrNo" },
                values: new object[] { "Shift Report", new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), 108 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8b35e363-cc2d-438a-b2e6-eeb45f243c70"),
                columns: new[] { "MenuParentId", "SrNo" },
                values: new object[] { new Guid("c88b9bd6-14a4-4e72-9781-a465aabb3576"), 112 });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc7"),
                column: "SrNo",
                value: 57);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("8fd3abad-5d17-485a-b192-c91521820bc8"),
                column: "SrNo",
                value: 58);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94fe850f-d059-48f2-8c2d-6833d256962b"),
                column: "SrNo",
                value: 85);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b4bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 81);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b5bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 83);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a83b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 79);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a86b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 82);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a89b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 86);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a90b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 110);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("a91b9bd6-14a4-4e72-9781-a465aabb3576"),
                column: "SrNo",
                value: 100);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b478a86d-ec26-4a63-94b2-0beb8b5be8dc"),
                column: "SrNo",
                value: 59);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                column: "SrNo",
                value: 84);
        }
    }
}
