using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class IncludeInSalarySlipcolumninpayhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncludeInSalarySlip",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "MovementTime",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncludeInSalarySlip",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.AlterColumn<DateTime>(
                name: "MovementTime",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");
        }
    }
}
