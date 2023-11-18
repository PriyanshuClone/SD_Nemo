using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class contact : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranchContactDetailes_CompanyBranches_GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyBranches",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyBranchContactDetailes",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranchContactDetailes_GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "GuidCompanyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "TCompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "GuidCompanyBranchContactDetailsId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchContactPerson",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchPrimaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchPrimaryPhoneNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchSecondaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchSecondaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TBranchSecondaryPhoneNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "TDateFormat",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TIndustry",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.RenameColumn(
                name: "guidAddressId",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "CompanyId");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "AddressId");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "CompanyBranchId");

            migrationBuilder.RenameColumn(
                name: "TBranchPrimaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "SecondaryMobileNo");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "GuidRecordInsertedBy",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "CompanyBranchId");

            migrationBuilder.RenameColumn(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "CompanyBranchContactDetailId");

            migrationBuilder.RenameColumn(
                name: "TDateFieldSeperator",
                schema: "dbo",
                table: "Companies",
                newName: "Industry");

            migrationBuilder.RenameColumn(
                name: "TCompanyName",
                schema: "dbo",
                table: "Companies",
                newName: "DateFormat");

            migrationBuilder.RenameColumn(
                name: "NStatus",
                schema: "dbo",
                table: "Companies",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "guidCompanyId",
                schema: "dbo",
                table: "Companies",
                newName: "CompanyId");

            migrationBuilder.AddColumn<string>(
                name: "CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPerson",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SecondaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DateFieldSeperator",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyBranches",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyBranchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyBranchContactDetailes",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "CompanyBranchContactDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranchContactDetailes_CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranchContactDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranchContactDetailes_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyBranches",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranches_CompanyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyBranchContactDetailes",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranchContactDetailes_CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "CompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "ContactPerson",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "PrimaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "PrimaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "SecondaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "DateFieldSeperator",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "guidAddressId");

            migrationBuilder.RenameColumn(
                name: "AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "GuidRecordUpdatedBy");

            migrationBuilder.RenameColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranches",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "SecondaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "TBranchPrimaryMobileNo");

            migrationBuilder.RenameColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "GuidRecordInsertedBy");

            migrationBuilder.RenameColumn(
                name: "CompanyBranchContactDetailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                newName: "GuidCompanyBranchId");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "dbo",
                table: "Companies",
                newName: "NStatus");

            migrationBuilder.RenameColumn(
                name: "Industry",
                schema: "dbo",
                table: "Companies",
                newName: "TDateFieldSeperator");

            migrationBuilder.RenameColumn(
                name: "DateFormat",
                schema: "dbo",
                table: "Companies",
                newName: "TCompanyName");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                schema: "dbo",
                table: "Companies",
                newName: "guidCompanyId");

            migrationBuilder.AddColumn<Guid>(
                name: "GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "CompanyBranches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "CompanyBranches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidCompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TCompanyBranchName",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidCompanyBranchContactDetailsId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordInsertedOn",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtRecordUpdatedOn",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuidRecordUpdatedBy",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchContactPerson",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchPrimaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchPrimaryPhoneNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchSecondaryEmailId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchSecondaryMobileNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TBranchSecondaryPhoneNo",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TDateFormat",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TIndustry",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyBranches",
                schema: "dbo",
                table: "CompanyBranches",
                column: "GuidCompanyBranchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyBranchContactDetailes",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "GuidCompanyBranchContactDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranchContactDetailes_GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "GuidCompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranchContactDetailes_CompanyBranches_GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "GuidCompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "GuidCompanyBranchId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
