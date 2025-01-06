using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class fkDepartDesig_BonusRule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DesignationId",
                schema: "dbo",
                table: "BonusRules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_DepartmentId",
                schema: "dbo",
                table: "BonusRules",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_DesignationId",
                schema: "dbo",
                table: "BonusRules",
                column: "DesignationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_Departments_DepartmentId",
                schema: "dbo",
                table: "BonusRules",
                column: "DepartmentId",
                principalSchema: "dbo",
                principalTable: "Departments",
                principalColumn: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BonusRules_Designations_DesignationId",
                schema: "dbo",
                table: "BonusRules",
                column: "DesignationId",
                principalSchema: "dbo",
                principalTable: "Designations",
                principalColumn: "DesignationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_Departments_DepartmentId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropForeignKey(
                name: "FK_BonusRules_Designations_DesignationId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_DepartmentId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropIndex(
                name: "IX_BonusRules_DesignationId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                schema: "dbo",
                table: "BonusRules");

            migrationBuilder.DropColumn(
                name: "DesignationId",
                schema: "dbo",
                table: "BonusRules");
        }
    }
}
