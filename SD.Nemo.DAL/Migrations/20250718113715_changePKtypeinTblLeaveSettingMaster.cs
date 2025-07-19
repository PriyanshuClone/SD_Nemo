using System;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class changePKtypeinTblLeaveSettingMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           


            // Drop the primary key
            migrationBuilder.DropPrimaryKey(
                name: "PK_LeaveSettingMasters",
                schema: "dbo",
                table: "LeaveSettingMasters");

            // Drop the old int identity column
            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveSettingMasters");

            // Add the new Guid column
            migrationBuilder.AddColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveSettingMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            // Add primary key again
            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveSettingMasters",
                schema: "dbo",
                table: "LeaveSettingMasters",
                column: "LeaveSettingMasterId");




        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            // Drop the Guid column and primary key
        migrationBuilder.DropPrimaryKey(
            name: "PK_LeaveSettingMasters",
            schema: "dbo",
            table: "LeaveSettingMasters");

            migrationBuilder.DropColumn(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveSettingMasters");

            // Re-add the old int column
            migrationBuilder.AddColumn<int>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveSettingMasters",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            // Re-add primary key
            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveSettingMasters",
                schema: "dbo",
                table: "LeaveSettingMasters",
                column: "LeaveSettingMasterId");





           
        }
    }
}
