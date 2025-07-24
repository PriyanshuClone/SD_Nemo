using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class correctWeeklyOff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Drop Foreign Key
            migrationBuilder.DropForeignKey(
                name: "FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs");

            // Step 2: Drop Primary Keys
            migrationBuilder.DropPrimaryKey(
                name: "PK_Weeklyoffs",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttendenceModuleSetups",
                schema: "dbo",
                table: "AttendenceModuleSetups");

            // Step 3: Drop old int columns
            migrationBuilder.DropColumn(
                name: "weeklyoffId",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.DropColumn(
                name: "AttendenceModuleId",
                schema: "dbo",
                table: "AttendenceModuleSetups");

            migrationBuilder.DropIndex(
                name: "IX_Weeklyoffs_AttendenceModuleId",
                table: "Weeklyoffs");

            migrationBuilder.DropColumn(
                name: "AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs");

            // Step 4: Add new Guid columns
            migrationBuilder.AddColumn<Guid>(
                name: "weeklyoffId",
                schema: "dbo",
                table: "Weeklyoffs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "AttendenceModuleId",
                schema: "dbo",
                table: "AttendenceModuleSetups",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "AttendenceModuleId",
                table: "Weeklyoffs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            // Step 5: Add PKs on GUID columns
            migrationBuilder.AddPrimaryKey(
                name: "PK_Weeklyoffs",
                schema: "dbo",
                table: "Weeklyoffs",
                column: "WeeklyoffId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttendenceModuleSetups",
                schema: "dbo",
                table: "AttendenceModuleSetups",
                column: "AttendenceModuleId");


            // Step 6: Add FK from Weeklyoffs → AttendenceModuleSetups
            migrationBuilder.AddForeignKey(
                name: "FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs",
                column: "AttendenceModuleId",
                principalSchema: "dbo",
                principalTable: "AttendenceModuleSetups",
                principalColumn: "AttendenceModuleId",
                onDelete: ReferentialAction.Cascade);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuRoleMappings",
                keyColumn: "MenuRoleMappingId",
                keyValue: new Guid("39188b66-6c5b-46fe-f2d3-08dd49ca0c67"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("94c848a7-e087-43ec-ad31-a67fa5904bcf"));

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "Weeklyoffs");

            migrationBuilder.AlterColumn<int>(
                name: "AttendenceModuleId",
                schema: "dbo",
                table: "Weeklyoffs",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "weeklyoffId",
                schema: "dbo",
                table: "Weeklyoffs",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "AttendenceModuleId",
                schema: "dbo",
                table: "AttendenceModuleSetups",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");
        }
    }
}
