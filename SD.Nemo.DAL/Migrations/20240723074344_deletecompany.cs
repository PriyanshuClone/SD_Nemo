using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deletecompany : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId",
                principalSchema: "dbo",
                principalTable: "CompanyGroups",
                principalColumn: "CompanyGroupId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId",
                principalSchema: "dbo",
                principalTable: "CompanyGroups",
                principalColumn: "CompanyGroupId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
