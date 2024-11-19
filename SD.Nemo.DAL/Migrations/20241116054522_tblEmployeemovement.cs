using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblEmployeemovement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeMovements",
                schema: "dbo",
                columns: table => new
                {
                    MovementID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    MovementTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeMovements", x => x.MovementID);
                    table.ForeignKey(
                        name: "FK_EmployeeMovements_AttendenceSources_SourceID",
                        column: x => x.SourceID,
                        principalSchema: "dbo",
                        principalTable: "AttendenceSources",
                        principalColumn: "SourceID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeMovements_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMovements_EmployeeId",
                schema: "dbo",
                table: "EmployeeMovements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMovements_SourceID",
                schema: "dbo",
                table: "EmployeeMovements",
                column: "SourceID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeMovements",
                schema: "dbo");
        }
    }
}
