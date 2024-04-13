using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class SolvedIssu_priyanshu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EligibilityMaxSalaryLimit",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibilityMinSalaryLimit",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsIncludeInCTC",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsOverrideAtCompanyLevel",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsOverrideAtEmployeeLevel",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaxSalaryAmt",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MinSalaryAmt",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayHeadFrequency",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PayHeadMaxAmount",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayHeadMaxSalaryAmountAsPerCompany",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayHeadMaxSalaryAmountEmployee",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayHeadType",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeads_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId",
                principalSchema: "dbo",
                principalTable: "PayHeadGroups",
                principalColumn: "PayHeadGroupId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropIndex(
                name: "IX_PayHeads_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "EligibilityMaxSalaryLimit",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "EligibilityMinSalaryLimit",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsIncludeInCTC",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsOverrideAtCompanyLevel",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "IsOverrideAtEmployeeLevel",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "MaxSalaryAmt",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "MinSalaryAmt",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadFrequency",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadMaxAmount",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadMaxSalaryAmountAsPerCompany",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadMaxSalaryAmountEmployee",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.DropColumn(
                name: "PayHeadType",
                schema: "dbo",
                table: "PayHeads");
        }
    }
}
