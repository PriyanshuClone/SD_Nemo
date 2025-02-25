using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class TDS_MenuDAta : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22444069-4752-4c14-af1c-000beeb4f11c"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath" },
                values: new object[] { "TDS", "TDS", "/employee/employeeTdsList" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("22444069-4752-4c14-af1c-000beeb4f11c"),
                columns: new[] { "MenuDisplayName", "MenuName", "MenuPath" },
                values: new object[] { "Supervisor", "Supervisor", "/employee/supervisor" });
        }
    }
}
