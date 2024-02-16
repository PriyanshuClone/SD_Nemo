using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class labourwelfare : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LabourWelfares",
                schema: "dbo",
                columns: table => new
                {
                    LabourWelfareId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LabourWelfareEmployeeContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LabourWelfareEmployerContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LabourWelfareDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LabourWelfareStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabourWelfares", x => x.LabourWelfareId);
                    table.ForeignKey(
                        name: "FK_LabourWelfares_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabourWelfares_CompanyBranchId",
                schema: "dbo",
                table: "LabourWelfares",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LabourWelfares",
                schema: "dbo");
        }
    }
}
