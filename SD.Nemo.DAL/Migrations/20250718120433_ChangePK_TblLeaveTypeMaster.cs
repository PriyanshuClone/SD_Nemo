using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ChangePK_TblLeaveTypeMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_LeaveTypeMasters",
            schema: "dbo",
            table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.AddColumn<Guid>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveTypeMasters",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "LeavetypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_LeaveTypeMasters",
            schema: "dbo",
            table: "LeaveTypeMasters");

            migrationBuilder.DropColumn(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.AddColumn<int>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeaveTypeMasters",
                schema: "dbo",
                table: "LeaveTypeMasters",
                column: "LeavetypeId");
        }
    }
}
