using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddtblHist_EmployeeContactDetailes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DataRetentionSettings",
                schema: "dbo",
                table: "DataRetentionSettings");

            migrationBuilder.DropColumn(
                name: "DataRetentionId",
                schema: "dbo",
                table: "DataRetentionSettings");

            migrationBuilder.AddColumn<Guid>(
                name: "DataRetentionId",
                schema: "dbo",
                table: "DataRetentionSettings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataRetentionSettings",
                schema: "dbo",
                table: "DataRetentionSettings",
                column: "DataRetentionId");

            migrationBuilder.CreateTable(
                name: "Hist_EmployeeContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeContactDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PersonalEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeatingType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtensionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hist_EmployeeContactDetailes", x => x.EmployeeContactDetailsId);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hist_EmployeeContactDetailes_Employees_Email",
                        column: x => x.Email,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeContactDetailes_EmployeeId",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hist_EmployeeContactDetailes",
                schema: "dbo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataRetentionSettings",
                schema: "dbo",
                table: "DataRetentionSettings");

            migrationBuilder.DropColumn(
                name: "DataRetentionId",
                schema: "dbo",
                table: "DataRetentionSettings");

            migrationBuilder.AddColumn<int>(
                name: "DataRetentionId",
                schema: "dbo",
                table: "DataRetentionSettings",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataRetentionSettings",
                schema: "dbo",
                table: "DataRetentionSettings",
                column: "DataRetentionId");
        }
    }
}
