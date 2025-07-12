using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addcolumncategoryintosalary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries",
                column: "MinimumWagesCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries",
                column: "MinimumWagesCategoryId",
                principalSchema: "dbo",
                principalTable: "MinimumWagesCategories",
                principalColumn: "MinimumWagesCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_MinimumWagesCategories_MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "MinimumWagesCategoryId",
                schema: "dbo",
                table: "Salaries");
        }
    }
}
