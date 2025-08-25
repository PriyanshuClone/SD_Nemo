using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_overtimeDailyDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OvertimeDailyDetails",
                schema: "dbo",
                columns: table => new
                {
                    OvertimeDailyDetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CalculatedOT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApprovelDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchOTSettingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MovementID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedByEmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OvertimeDailyDetails", x => x.OvertimeDailyDetailID);
                    table.ForeignKey(
                        name: "FK_OvertimeDailyDetails_BranchOvertimeSettings_BranchOTSettingID",
                        column: x => x.BranchOTSettingID,
                        principalSchema: "dbo",
                        principalTable: "BranchOvertimeSettings",
                        principalColumn: "BranchOvertimeSettingID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID",
                        column: x => x.ApprovedByEmployeeID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OvertimeDailyDetails_EmployeeBasicDetailes_EmployeeID",
                        column: x => x.EmployeeID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OvertimeDailyDetails_EmployeeMovements_MovementID",
                        column: x => x.MovementID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeMovements",
                        principalColumn: "MovementID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_ApprovedByEmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "ApprovedByEmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_BranchOTSettingID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "BranchOTSettingID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_EmployeeID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeDailyDetails_MovementID",
                schema: "dbo",
                table: "OvertimeDailyDetails",
                column: "MovementID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OvertimeDailyDetails",
                schema: "dbo");
        }
    }
}
