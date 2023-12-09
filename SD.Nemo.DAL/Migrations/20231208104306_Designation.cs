using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Designation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PincCode",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "PinCode");

            migrationBuilder.CreateTable(
                name: "Designations",
                schema: "dbo",
                columns: table => new
                {
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.DesignationId);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeEducationDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeEducationDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmployeeQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeYearOfPassing = table.Column<int>(type: "int", nullable: true),
                    EmployeeBoardOrUniversity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePercentageSecured = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeCgpasecured = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeCertificateImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeMarksheetImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEducationDetails", x => x.EmployeeEducationDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEducationDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Designations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeEducationDetails",
                schema: "dbo");

            migrationBuilder.RenameColumn(
                name: "PinCode",
                schema: "dbo",
                table: "AddressDetailes",
                newName: "PincCode");
        }
    }
}
