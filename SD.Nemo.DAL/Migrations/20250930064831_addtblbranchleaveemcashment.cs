using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addtblbranchleaveemcashment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BranchLeaveEncashmentSettings",
                schema: "dbo",
                columns: table => new
                {
                    BranchLeaveId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaxEncashmentDays = table.Column<int>(type: "int", nullable: true),
                    MinLeaveBalance = table.Column<int>(type: "int", nullable: true),
                    TaxExemptionLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TDSRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchLeaveEncashmentSettings", x => x.BranchLeaveId);
                    table.ForeignKey(
                        name: "FK_BranchLeaveEncashmentSettings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BranchLeaveEncashmentSettings_CompanyBranchId",
                schema: "dbo",
                table: "BranchLeaveEncashmentSettings",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchLeaveEncashmentSettings",
                schema: "dbo");
        }
    }
}
