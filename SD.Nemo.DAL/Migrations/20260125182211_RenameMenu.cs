using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RenameMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "Reimbursement Claim", "Reimbursement Claim" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("df65a9d2-1413-4e71-bc21-43cd4cc73e78"),
                columns: new[] { "MenuDisplayName", "MenuName" },
                values: new object[] { "Reimbursement Request", "Request" });
        }
    }
}
