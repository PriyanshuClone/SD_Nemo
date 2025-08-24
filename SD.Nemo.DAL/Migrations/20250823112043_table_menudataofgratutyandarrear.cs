using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class table_menudataofgratutyandarrear : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuMasters",
                columns: new[] { "MenuID", "MenuDisplayName", "MenuName", "MenuParentId", "MenuPath", "Remarks", "SrNo", "Status" },
                values: new object[,]
                {
                    { new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"), "Arrear Calculation", "Arrear-Calculation", new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"), "/arrear/arrear-calculation", "Testing", 96, 1 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("10448b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("13fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("10548b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("31fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MenuRoleMappings",
                columns: new[] { "MenuRoleMappingId", "MenuID", "RoleID" },
                values: new object[,]
                {
                    { new Guid("10458b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("14fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("10468b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("15fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("10538b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("12488b66-6c5b-46fe-f2d3-08dd49ca0c67") },
                    { new Guid("10558b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("32fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") },
                    { new Guid("10568b66-7c5b-46fe-f2d3-08dd49ca0c67"), new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"), new Guid("24c37ee9-70f2-4ac0-fa83-08dd49b50109") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

           

           

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10448b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10458b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10468b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            

          

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10538b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10548b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10558b66-7c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("10568b66-7c5b-46fe-f2d3-08dd49ca0c67"));

           

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("33fa1336-63f0-4ac0-8fcf-006ee1297141"));

          

         
        }
    }
}
