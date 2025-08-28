using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class BranchIdInside_Shift : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "Shifts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_CompanyBranchId",
                schema: "dbo",
                table: "Shifts",
                column: "CompanyBranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shifts_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "Shifts",
                column: "CompanyBranchId",
                principalSchema: "dbo",
                principalTable: "CompanyBranches",
                principalColumn: "CompanyBranchId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shifts_CompanyBranches_CompanyBranchId",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropIndex(
                name: "IX_Shifts_CompanyBranchId",
                schema: "dbo",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "CompanyBranchId",
                schema: "dbo",
                table: "Shifts");
        }
    }
}
