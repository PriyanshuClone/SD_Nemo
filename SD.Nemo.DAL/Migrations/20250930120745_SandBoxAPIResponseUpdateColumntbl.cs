using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class SandBoxAPIResponseUpdateColumntbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Timestamp",
                schema: "dbo",
                table: "SandBoxAPIResponses");

            migrationBuilder.AlterColumn<int>(
                name: "Code",
                schema: "dbo",
                table: "SandBoxAPIResponses",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_SandBoxAPIResponses_SandBoxAPIRequestID",
                schema: "dbo",
                table: "SandBoxAPIResponses",
                column: "SandBoxAPIRequestID");

            migrationBuilder.AddForeignKey(
                name: "FK_SandBoxAPIResponses_SandBoxAPIRequests_SandBoxAPIRequestID",
                schema: "dbo",
                table: "SandBoxAPIResponses",
                column: "SandBoxAPIRequestID",
                principalSchema: "dbo",
                principalTable: "SandBoxAPIRequests",
                principalColumn: "SandBoxAPIRequestID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SandBoxAPIResponses_SandBoxAPIRequests_SandBoxAPIRequestID",
                schema: "dbo",
                table: "SandBoxAPIResponses");

            migrationBuilder.DropIndex(
                name: "IX_SandBoxAPIResponses_SandBoxAPIRequestID",
                schema: "dbo",
                table: "SandBoxAPIResponses");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "dbo",
                table: "SandBoxAPIResponses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                schema: "dbo",
                table: "SandBoxAPIResponses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
