using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddColumnsToBranchProbationSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "dbo",
                table: "BranchProbationSettings",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BranchProbationSettings_DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchProbationSettings_DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings",
                column: "DesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BranchProbationSettings_Departments_DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings",
                column: "DepartmentId",
                principalSchema: "dbo",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BranchProbationSettings_Designations_DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings",
                column: "DesignationId",
                principalSchema: "dbo",
                principalTable: "Designations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BranchProbationSettings_Departments_DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_BranchProbationSettings_Designations_DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropIndex(
                name: "IX_BranchProbationSettings_DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropIndex(
                name: "IX_BranchProbationSettings_DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropColumn(
                name: "DesignationId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                schema: "dbo",
                table: "BranchProbationSettings");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "dbo",
                table: "BranchProbationSettings");
        }
    }
}

