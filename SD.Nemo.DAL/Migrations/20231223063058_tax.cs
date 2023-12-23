using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tax : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeDob",
                schema: "dbo",
                table: "EmployeePersonalDetails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CompanyTaxDeductors",
                schema: "dbo",
                columns: table => new
                {
                    CompanyTaxDeductorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaxDeductorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxDeductorFatherName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxDeductorDesignation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxDeductorMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxDeductorEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuidCompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyTaxDeductors", x => x.CompanyTaxDeductorId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyTaxDeductors",
                schema: "dbo");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EmployeeDob",
                schema: "dbo",
                table: "EmployeePersonalDetails",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
