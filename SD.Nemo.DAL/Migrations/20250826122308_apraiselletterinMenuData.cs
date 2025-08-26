using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class apraiselletterinMenuData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "Gratuity calculation", "Gratuitycalculation" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "SrNo",
                value: 97);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[] { new Guid("22644069-4752-4c14-af1c-000beeb4f11c"), "Appraisel letter", "Appraisel-letter", new Guid("22144069-4752-4c14-af1c-000beeb4f11c"), "/employee/appraisel-letter", "Testing", 98, 1 });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[] { new Guid("27288b66-6c5b-46fe-f2d3-08dd49ca0c67"), new Guid("22644069-4752-4c14-af1c-000beeb4f11c"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("27288b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22644069-4752-4c14-af1c-000beeb4f11c"));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "Gratuity calculator", "Gratuitycalculator" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"),
                column: "SrNo",
                value: 96);
        }
    }
}
