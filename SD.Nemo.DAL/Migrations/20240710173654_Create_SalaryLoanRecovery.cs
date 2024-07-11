using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Create_SalaryLoanRecovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalaryLoanRecoveries",
                schema: "dbo",
                columns: table => new
                {
                    SalaryLoanRecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SalaryID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryLoanRecoveries", x => x.SalaryLoanRecoveryId);
                    table.ForeignKey(
                        name: "FK_SalaryLoanRecoveries_Salaries_SalaryID",
                        column: x => x.SalaryID,
                        principalSchema: "dbo",
                        principalTable: "Salaries",
                        principalColumn: "SalaryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalaryLoanRecoveries_SalaryID",
                schema: "dbo",
                table: "SalaryLoanRecoveries",
                column: "SalaryID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalaryLoanRecoveries",
                schema: "dbo");
        }
    }
}
