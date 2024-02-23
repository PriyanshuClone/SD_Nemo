using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class newchangegratuity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GratuityRules",
                schema: "dbo",
                columns: table => new
                {
                    GratuituRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxGratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NoOfDaysToCalculate = table.Column<int>(type: "int", nullable: false),
                    NoOfDaysInMonth = table.Column<int>(type: "int", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GratuityRuleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EligibilityLimitInYears = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GratuityRules", x => x.GratuituRuleId);
                    table.ForeignKey(
                        name: "FK_GratuityRules_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GratuityRules_PayHeadId",
                schema: "dbo",
                table: "GratuityRules",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GratuityRules",
                schema: "dbo");
        }
    }
}
