using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class perquisites : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblEmployeePerquisites",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DValueOfPerquisitesAsPerRule = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DAmountRecoveredFromEmployee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DAmountChargableToTax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeePerquisites", x => x.GuidPerquisitesCalculationId);
                    table.ForeignKey(
                        name: "FK_TblEmployeePerquisites_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TblEmployeePerquisites_TblPerquisitesHeads_GuidPerquisitesHeadId",
                        column: x => x.GuidPerquisitesHeadId,
                        principalSchema: "dbo",
                        principalTable: "TblPerquisitesHeads",
                        principalColumn: "GuidPerquisitesHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TblEmployeeReimbursements",
                schema: "dbo",
                columns: table => new
                {
                    GuidEmployeeReimbursementsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DReimbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TBillNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeeReimbursements", x => x.GuidEmployeeReimbursementsId);
                    table.ForeignKey(
                        name: "FK_TblEmployeeReimbursements_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TblEmployeeReimbursements_TblReimbursementsHeads_GuidReimbursementsHeadId",
                        column: x => x.GuidReimbursementsHeadId,
                        principalSchema: "dbo",
                        principalTable: "TblReimbursementsHeads",
                        principalColumn: "GuidReimbursementsHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeePerquisites_EmployeeId",
                schema: "dbo",
                table: "TblEmployeePerquisites",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeePerquisites_GuidPerquisitesHeadId",
                schema: "dbo",
                table: "TblEmployeePerquisites",
                column: "GuidPerquisitesHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeReimbursements_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeReimbursements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeReimbursements_GuidReimbursementsHeadId",
                schema: "dbo",
                table: "TblEmployeeReimbursements",
                column: "GuidReimbursementsHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblEmployeePerquisites",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblEmployeeReimbursements",
                schema: "dbo");
        }
    }
}
