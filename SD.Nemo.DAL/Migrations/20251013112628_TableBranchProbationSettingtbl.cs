using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class TableBranchProbationSettingtbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "IsOnProbation",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "BranchProbationSettings",
                schema: "dbo",
                columns: table => new
                {
                    BranchProbationSettingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProbationPeriodDays = table.Column<int>(type: "int", nullable: false),
                    IsProbationMandatory = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchProbationSettings", x => x.BranchProbationSettingId);
                    table.ForeignKey(
                        name: "FK_BranchProbationSettings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BranchProbationSettings_CompanyBranchId",
                schema: "dbo",
                table: "BranchProbationSettings",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchProbationSettings",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "IsOnProbation",
                schema: "dbo",
                table: "EmployeeBasicDetailes");
        }
    }
}
