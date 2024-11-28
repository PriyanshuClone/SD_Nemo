using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_ReimbursementRequestStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "ReimbursementRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "ReimbursementRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "ReimbursementRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "ReimbursementRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ReimbursementRequestStatuses",
                schema: "dbo",
                columns: table => new
                {
                    ReimbursementRequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimbursementRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOFRequestStatus = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReimbursedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RequestStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementRequestStatuses", x => x.ReimbursementRequestStatusId);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequestStatuses_ReimbursementRequests_ReimbursementRequestId",
                        column: x => x.ReimbursementRequestId,
                        principalSchema: "dbo",
                        principalTable: "ReimbursementRequests",
                        principalColumn: "ReimbursementRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimbursementRequestStatuses_ReimburshmentLimits_ReimburshmentLimitsId",
                        column: x => x.ReimburshmentLimitsId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentLimits",
                        principalColumn: "ReimburshmentLimitsId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequestStatuses_ReimbursementRequestId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses",
                column: "ReimbursementRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimbursementRequestStatuses_ReimburshmentLimitsId",
                schema: "dbo",
                table: "ReimbursementRequestStatuses",
                column: "ReimburshmentLimitsId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimbursementRequestStatuses",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "ReimbursementRequests");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "ReimbursementRequests");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "ReimbursementRequests");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "ReimbursementRequests");
        }
    }
}
