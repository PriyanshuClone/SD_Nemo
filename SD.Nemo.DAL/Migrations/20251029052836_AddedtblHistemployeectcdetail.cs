using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddedtblHistemployeectcdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hist_EmployeeCtcDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeCtcDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_EmployeeCtcDetails", x => x.EmployeeCtcDetailId);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId",
                        column: x => x.EmployeeCtcId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcs",
                        principalColumn: "EmployeeCtcId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeCtcDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeCtcDetails_EmployeeCtcId",
                schema: "dbo",
                table: "Hist_EmployeeCtcDetails",
                column: "EmployeeCtcId");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeCtcDetails_PayHeadId",
                schema: "dbo",
                table: "Hist_EmployeeCtcDetails",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_EmployeeCtcDetails",
                schema: "dbo");
        }
    }
}
