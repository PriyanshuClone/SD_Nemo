using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class updatedPerquisites : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads");

            migrationBuilder.DropColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements");

            migrationBuilder.DropColumn(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeePerquisites");

            migrationBuilder.DropColumn(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
