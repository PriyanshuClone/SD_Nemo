using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tbleEmployeeResponsblityMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeResponsblityMappings",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeResponsblityMappingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResponsiblityArchMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeResponsblityMappings", x => x.EmployeeResponsblityMappingID);
                    table.ForeignKey(
                        name: "FK_EmployeeResponsblityMappings_Employees_Email",
                        column: x => x.Email,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Email",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeResponsblityMappings_ResponsiblityArchMappings_ResponsiblityArchMappingId",
                        column: x => x.ResponsiblityArchMappingId,
                        principalSchema: "dbo",
                        principalTable: "ResponsiblityArchMappings",
                        principalColumn: "ResponsiblityArchMappingID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeResponsblityMappings_Email",
                schema: "dbo",
                table: "EmployeeResponsblityMappings",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeResponsblityMappings_ResponsiblityArchMappingId",
                schema: "dbo",
                table: "EmployeeResponsblityMappings",
                column: "ResponsiblityArchMappingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeResponsblityMappings",
                schema: "dbo");
        }
    }
}
