using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class vpfdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeVpfDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeVpfDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeVpfEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeVpfFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeVpfAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeVpfPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeVpfDetails", x => x.EmployeeVpfDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeeVpfDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeVpfDetails_PayHeadDeductions_PayHeadDeductionId",
                        column: x => x.PayHeadDeductionId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadDeductions",
                        principalColumn: "PayHeadDeductionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeVpfDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeVpfDetails_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "PayHeadDeductionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeVpfDetails",
                schema: "dbo");
        }
    }
}
