using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddnewtblGratuities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gratuities",
                schema: "dbo",
                columns: table => new
                {
                    GratuityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicePeriod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gratuities", x => x.GratuityId);
                    table.ForeignKey(
                        name: "FK_Gratuities_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gratuities_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gratuities_EmployeeId",
                schema: "dbo",
                table: "Gratuities",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Gratuities_PayHeadId",
                schema: "dbo",
                table: "Gratuities",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gratuities",
                schema: "dbo");
        }
    }
}
