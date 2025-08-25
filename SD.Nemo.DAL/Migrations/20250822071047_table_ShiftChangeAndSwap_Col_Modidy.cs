using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class table_ShiftChangeAndSwap_Col_Modidy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AlterColumn<DateTime>(
                name: "RequestDate",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReplacedEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovelDate",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Requeststatus",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftChangeAndSwaps_ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "ApprovedByEmployeeID");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "ApprovedByEmployeeID",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId");

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps");

          

            migrationBuilder.DropIndex(
                name: "IX_ShiftChangeAndSwaps_ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps");

            migrationBuilder.DropColumn(
                name: "ApprovedByEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps");

            migrationBuilder.DropColumn(
                name: "Requeststatus",
                schema: "dbo",
                table: "ShiftChangeAndSwaps");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RequestDate",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ReplacedEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovelDate",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

          
        }
    }
}
