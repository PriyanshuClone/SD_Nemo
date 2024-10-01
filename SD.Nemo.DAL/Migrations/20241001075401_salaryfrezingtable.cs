using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class salaryfrezingtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalaryFreezings",
                schema: "dbo",
                columns: table => new
                {
                    SalaryFreezingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SalaryMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayRunDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalEmployees = table.Column<int>(type: "int", nullable: false),
                    TotalCTC = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalCalculatedCTC = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FreezeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeozenStatus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryFreezings", x => x.SalaryFreezingID);
                    table.ForeignKey(
                        name: "FK_SalaryFreezings_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SalaryFreezings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalaryFreezings_CompanyBranchId",
                schema: "dbo",
                table: "SalaryFreezings",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_SalaryFreezings_CompanyId",
                schema: "dbo",
                table: "SalaryFreezings",
                column: "CompanyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalaryFreezings",
                schema: "dbo");
        }
    }
}
