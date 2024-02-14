using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class encrypt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadDeductions",
                columns: table => new
                {
                    GuidPayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TPayHeadDeductionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TPayHeadDeductionDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadDeductions", x => x.GuidPayHeadDeductionId);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeEsiDetails",
                columns: table => new
                {
                    GuidEmployeeEsiDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidPayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtEmployeeEsiEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BIncludeEsiEmployerContributionInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEsiDetails", x => x.GuidEmployeeEsiDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_GuidEmployeeId",
                        column: x => x.GuidEmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeEsiDetails_PayHeadDeductions_GuidPayHeadDeductionId",
                        column: x => x.GuidPayHeadDeductionId,
                        principalTable: "PayHeadDeductions",
                        principalColumn: "GuidPayHeadDeductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEsiDetails_GuidEmployeeId",
                table: "EmployeeEsiDetails",
                column: "GuidEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEsiDetails_GuidPayHeadDeductionId",
                table: "EmployeeEsiDetails",
                column: "GuidPayHeadDeductionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeEsiDetails");

            migrationBuilder.DropTable(
                name: "PayHeadDeductions");
        }
    }
}
