using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changedatatypelonginholidaymaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 🔹 Pehle naya BIGINT column add karo (Temporary column)
            migrationBuilder.AddColumn<long>(
                name: "Date_temp",
                table: "HolidayMasters",
                type: "bigint",
                nullable: false,
                defaultValue: 0);

            // 🔹 Pehle se jo datetime2 values hain, unko Unix Timestamp (BIGINT) me convert karo
            migrationBuilder.Sql(@"
            UPDATE HolidayMasters 
            SET Date_temp = DATEDIFF(SECOND, '1970-01-01', Date)
        ");

            // 🔹 Purana `Date` column delete karo
            migrationBuilder.DropColumn(name: "Date", table: "HolidayMasters");

            // 🔹 `Date_temp` column ka naam `Date` me rename karo
            migrationBuilder.RenameColumn(
                name: "Date_temp",
                table: "HolidayMasters",
                newName: "Date"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 🔹 Reverse migration: BIGINT → DATETIME2
            migrationBuilder.AddColumn<DateTime>(
                name: "Date_temp",
                table: "HolidayMasters",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.Sql(@"
            UPDATE HolidayMasters 
            SET Date_temp = DATEADD(SECOND, Date, '1970-01-01')
        ");

            migrationBuilder.DropColumn(name: "Date", table: "HolidayMasters");

            migrationBuilder.RenameColumn(
                name: "Date_temp",
                table: "HolidayMasters",
                newName: "Date"
            );
        }
    }

}
