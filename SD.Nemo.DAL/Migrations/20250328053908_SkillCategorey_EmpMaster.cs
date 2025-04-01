using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class SkillCategorey_EmpMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<Guid>(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "MinimumWagesCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "MinimumWagesCategoryId",
                principalSchema: "dbo",
                principalTable: "MinimumWagesCategories",
                principalColumn: "MinimumWagesCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeBasicDetailes_MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

           

            migrationBuilder.DropColumn(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
