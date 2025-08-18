using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class shiftChangeAndRequest_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShiftChangeAndSwaps",
                schema: "dbo",
                columns: table => new
                {
                    ShiftChangeAndSwapId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovelDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestEmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReplacedEmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftChangeAndSwaps", x => x.ShiftChangeAndSwapId);
                    table.ForeignKey(
                        name: "FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_ReplacedEmployeeID",
                        column: x => x.ReplacedEmployeeID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_RequestEmployeeID",
                        column: x => x.RequestEmployeeID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShiftChangeAndSwaps_Shifts_CurrentShiftID",
                        column: x => x.CurrentShiftID,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ShiftChangeAndSwaps_Shifts_RequestShiftID",
                        column: x => x.RequestShiftID,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShiftChangeAndSwaps_CurrentShiftID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "CurrentShiftID");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftChangeAndSwaps_ReplacedEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "ReplacedEmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftChangeAndSwaps_RequestEmployeeID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "RequestEmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftChangeAndSwaps_RequestShiftID",
                schema: "dbo",
                table: "ShiftChangeAndSwaps",
                column: "RequestShiftID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShiftChangeAndSwaps",
                schema: "dbo");
        }
    }
}
