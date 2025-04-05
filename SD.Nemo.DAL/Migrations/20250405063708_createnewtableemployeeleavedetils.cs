using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class createnewtableemployeeleavedetils : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MovementType",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.CreateTable(
                name: "EmployeeleaveDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeleaveDetailID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LeavetypeId = table.Column<int>(type: "int", nullable: true),
                    TotalEntitlement = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalEcumulated = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Availed = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAvailable = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalApplied = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeleaveDetails", x => x.EmployeeleaveDetailID);
                    table.ForeignKey(
                        name: "FK_EmployeeleaveDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId",
                        column: x => x.LeavetypeId,
                        principalSchema: "dbo",
                        principalTable: "LeaveTypeMasters",
                        principalColumn: "LeavetypeId");
                    table.ForeignKey(
                        name: "FK_EmployeeleaveDetails_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeleaveDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeleaveDetails_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeavetypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeleaveDetails_UtilityFinancialYearId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "UtilityFinancialYearId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeleaveDetails",
                schema: "dbo");

            migrationBuilder.AlterColumn<string>(
                name: "MovementType",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }
    }
}
