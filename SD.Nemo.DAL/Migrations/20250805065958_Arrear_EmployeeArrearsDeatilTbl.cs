using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Arrear_EmployeeArrearsDeatilTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeArrearDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeArrearDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayheadID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeArrearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentCTCValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    PreviousCTCValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CurrentValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    PreviousValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    DifferenceSalaryAmount = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeArrearDetails", x => x.EmployeeArrearDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeArrearDetails_EmployeeArrears_EmployeeArrearId",
                        column: x => x.EmployeeArrearId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeArrears",
                        principalColumn: "EmployeeArrearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeArrearDetails_PayHeads_PayheadID",
                        column: x => x.PayheadID,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrearDetails_EmployeeArrearId",
                schema: "dbo",
                table: "EmployeeArrearDetails",
                column: "EmployeeArrearId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeArrearDetails_PayheadID",
                schema: "dbo",
                table: "EmployeeArrearDetails",
                column: "PayheadID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeArrearDetails",
                schema: "dbo");
        }
    }
}
