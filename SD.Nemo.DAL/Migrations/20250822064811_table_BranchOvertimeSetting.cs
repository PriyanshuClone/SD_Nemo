using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class table_BranchOvertimeSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.CreateTable(
                name: "BranchOvertimeSettings",
                schema: "dbo",
                columns: table => new
                {
                    BranchOvertimeSettingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OTDailyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OTWeeklyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OTMonthlyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OTQuarterlyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OTAnuualyLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NormalOTRateMultiplierBase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NormalOTRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HolidayOTRateMultiplierBase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HolidayOTRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookKeeping = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThresholdHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EarlyEntryIncl = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchOvertimeSettings", x => x.BranchOvertimeSettingID);
                    table.ForeignKey(
                        name: "FK_BranchOvertimeSettings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

          

            migrationBuilder.CreateIndex(
                name: "IX_BranchOvertimeSettings_CompanyBranchId",
                schema: "dbo",
                table: "BranchOvertimeSettings",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchOvertimeSettings",
                schema: "dbo");

          
        }
    }
}
