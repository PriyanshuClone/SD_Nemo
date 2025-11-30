using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tbltdsslabsetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TDSSlabsSettings",
                schema: "dbo",
                columns: table => new
                {
                    TDSSlabsSettingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    TDSStandardDeductionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TDSSlabsSettings", x => x.TDSSlabsSettingID);
                    table.ForeignKey(
                        name: "FK_TDSSlabsSettings_TDSStandardDeductions_TDSStandardDeductionID",
                        column: x => x.TDSStandardDeductionID,
                        principalSchema: "dbo",
                        principalTable: "TDSStandardDeductions",
                        principalColumn: "TDSStandardDeductionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TDSSlabsSettings_TDSStandardDeductionID",
                schema: "dbo",
                table: "TDSSlabsSettings",
                column: "TDSStandardDeductionID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TDSSlabsSettings",
                schema: "dbo");
        }
    }
}
