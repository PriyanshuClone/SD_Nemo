using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ReimbursementRequest_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReimbursementRequests",
                schema: "dbo",
                columns: table => new
                {
                    ReimbursementRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfExpense = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RequestAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReceiptImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfRequest = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementRequests", x => x.ReimbursementRequestId);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_ReimburshmentLimits_ReimburshmentLimitsId",
                        column: x => x.ReimburshmentLimitsId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentLimits",
                        principalColumn: "ReimburshmentLimitsId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequests_ReimburshmentMasters_ReimburshmentMasterId",
                        column: x => x.ReimburshmentMasterId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentMasters",
                        principalColumn: "ReimburshmentMasterId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_EmployeeId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_ReimburshmentLimitsId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "ReimburshmentLimitsId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequests_ReimburshmentMasterId",
                schema: "dbo",
                table: "ReimbursementRequests",
                column: "ReimburshmentMasterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimbursementRequests",
                schema: "dbo");
        }
    }
}
