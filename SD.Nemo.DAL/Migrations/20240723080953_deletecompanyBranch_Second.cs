using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deletecompanyBranch_Second : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_Currencies_CurrencyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId",
                principalSchema: "dbo",
                principalTable: "CompanyGroups",
                principalColumn: "CompanyGroupId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_Currencies_CurrencyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CurrencyId",
                principalSchema: "dbo",
                principalTable: "Currencies",
                principalColumn: "CurrencyId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_Currencies_CurrencyId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId",
                principalSchema: "dbo",
                principalTable: "CompanyGroups",
                principalColumn: "CompanyGroupId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_Companies_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_Currencies_CurrencyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CurrencyId",
                principalSchema: "dbo",
                principalTable: "Currencies",
                principalColumn: "CurrencyId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
