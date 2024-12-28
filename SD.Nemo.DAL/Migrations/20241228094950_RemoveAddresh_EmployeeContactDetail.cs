using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveAddresh_EmployeeContactDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_AddressDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContactDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropColumn(
                name: "AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContactDetailes_AddressDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "AddressDetailes",
                principalColumn: "AddressId");
        }
    }
}
