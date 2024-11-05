using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeFamilyIdentification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeFamilyIdentificationProofs",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeFamilyIdentificationProofId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFamilyIdentificationType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeFamilyIdentificationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeFamilyIdentificationProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeFamilyIdentificationProofs", x => x.EmployeeFamilyIdentificationProofId);
                    table.ForeignKey(
                        name: "FK_EmployeeFamilyIdentificationProofs_EmployeeFamilyDetailes_EmployeeFamilyId",
                        column: x => x.EmployeeFamilyId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeFamilyDetailes",
                        principalColumn: "EmployeeFamilyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyIdentificationProofs_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyIdentificationProofs",
                column: "EmployeeFamilyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeFamilyIdentificationProofs",
                schema: "dbo");
        }
    }
}
