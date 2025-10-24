using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Audit_Attendencesource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audit_AttendenceSources",
                schema: "dbo",
                columns: table => new
                {
                    Audit_Attendenceid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_AttendenceSources", x => x.Audit_Attendenceid);
                    table.ForeignKey(
                        name: "FK_Audit_AttendenceSources_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Audit_AttendenceSources_CompanyBranchId",
                schema: "dbo",
                table: "Audit_AttendenceSources",
                column: "CompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Audit_AttendenceSources",
                schema: "dbo");
        }
    }
}
