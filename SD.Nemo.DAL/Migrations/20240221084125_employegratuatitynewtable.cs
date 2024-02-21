using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employegratuatitynewtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeGratuities",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeGratuityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GratuituRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    gratuityLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    gratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployerMaxGratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    yearsServed = table.Column<int>(type: "int", nullable: false),
                    monthsServed = table.Column<int>(type: "int", nullable: false),
                    OverrideMaxGratutityAmount = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeGratuities", x => x.EmployeeGratuityId);
                    table.ForeignKey(
                        name: "FK_EmployeeGratuities_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeGratuities_GratuityRules_GratuituRuleId",
                        column: x => x.GratuituRuleId,
                        principalSchema: "dbo",
                        principalTable: "GratuityRules",
                        principalColumn: "GratuituRuleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeGratuities_EmployeeId",
                schema: "dbo",
                table: "EmployeeGratuities",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeGratuities_GratuituRuleId",
                schema: "dbo",
                table: "EmployeeGratuities",
                column: "GratuituRuleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeGratuities",
                schema: "dbo");
        }
    }
}
