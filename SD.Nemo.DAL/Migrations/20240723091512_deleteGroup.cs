using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deleteGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
