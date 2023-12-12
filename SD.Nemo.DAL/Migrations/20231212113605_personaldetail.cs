using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class personaldetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AccountNumber",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "EmployeeIdentificationProofs",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeIdentificationProofId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeIdentificationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeIdentificationNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeIdentificationProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeIdentificationProofs", x => x.EmployeeIdentificationProofId);
                    table.ForeignKey(
                        name: "FK_EmployeeIdentificationProofs_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeePersonalDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeePersonalDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeDob = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    MaritalStatus = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EmployeeNationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeBloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePersonalDetails", x => x.EmployeePersonalDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeePersonalDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentificationProofs_EmployeeId",
                schema: "dbo",
                table: "EmployeeIdentificationProofs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePersonalDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeePersonalDetails",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeIdentificationProofs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeePersonalDetails",
                schema: "dbo");

            migrationBuilder.AlterColumn<int>(
                name: "AccountNumber",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
