using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employeeStatutory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeStatutoryIdentityNos",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeStatutoryIdentityNoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeePanno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePfno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeUanno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeEsino = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeStatutoryIdentityNos", x => x.EmployeeStatutoryIdentityNoId);
                    table.ForeignKey(
                        name: "FK_EmployeeStatutoryIdentityNos_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeStatutoryIdentityNos_EmployeeId",
                schema: "dbo",
                table: "EmployeeStatutoryIdentityNos",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeStatutoryIdentityNos",
                schema: "dbo");
        }
    }
}
