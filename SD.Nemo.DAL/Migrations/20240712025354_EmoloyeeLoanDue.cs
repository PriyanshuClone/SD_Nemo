using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmoloyeeLoanDue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeLoanDues",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLoanDueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InstallmentAmountDue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeLoanPayementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLoanDues", x => x.EmployeeLoanDueId);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanDues_EmployeeLoanPayments_EmployeeLoanPayementId",
                        column: x => x.EmployeeLoanPayementId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeLoanPayments",
                        principalColumn: "EmployeeLoanPayementId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanDues_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanDues",
                column: "EmployeeLoanPayementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeLoanDues",
                schema: "dbo");
        }
    }
}
