using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmpoyeeBonusDisbursmentOfPartAmount_Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeBonusDisbursmentPartAmounts",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeBonusDisbursmentPartAmountID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeBonusDisbursmentDetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusFreezingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisbursementMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisbursementPartAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBonusDisbursmentPartAmounts", x => x.EmployeeBonusDisbursmentPartAmountID);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentPartAmounts_BonusFreezings_BonusFreezingId",
                        column: x => x.BonusFreezingId,
                        principalSchema: "dbo",
                        principalTable: "BonusFreezings",
                        principalColumn: "BonusFreezingId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentPartAmounts_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EmployeeBonusDisbursmentPartAmounts_EmployeeBonusDisbursmentDetails_EmployeeBonusDisbursmentDetailID",
                        column: x => x.EmployeeBonusDisbursmentDetailID,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBonusDisbursmentDetails",
                        principalColumn: "EmployeeBonusDisbursmentDetailID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentPartAmounts_BonusFreezingId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                column: "BonusFreezingId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentPartAmounts_EmployeeBonusDisbursmentDetailID",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                column: "EmployeeBonusDisbursmentDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBonusDisbursmentPartAmounts_EmployeeId",
                schema: "dbo",
                table: "EmployeeBonusDisbursmentPartAmounts",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeBonusDisbursmentPartAmounts",
                schema: "dbo");
        }
    }
}
