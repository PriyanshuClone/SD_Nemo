using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeforeignkey_regularizationtypemaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId",
                table: "RegularizationTypeMasters");

            migrationBuilder.DropIndex(
                name: "IX_RegularizationTypeMasters_EmployeeId",
                table: "RegularizationTypeMasters");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "RegularizationTypeMasters");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "RegularizationTypeMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_RegularizationTypeMasters_EmployeeId",
                table: "RegularizationTypeMasters",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId",
                table: "RegularizationTypeMasters",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
