using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class USERLink_CompanyGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "CompanyGroups",
                type: "nvarchar(256)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyGroups_Email",
                schema: "dbo",
                table: "CompanyGroups",
                column: "Email");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyGroups_Employees_Email",
                schema: "dbo",
                table: "CompanyGroups",
                column: "Email",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Email",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyGroups_Employees_Email",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropIndex(
                name: "IX_CompanyGroups_Email",
                schema: "dbo",
                table: "CompanyGroups");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "dbo",
                table: "CompanyGroups");
        }
    }
}
