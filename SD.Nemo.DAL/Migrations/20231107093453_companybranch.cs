using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class companybranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyBranchContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    GuidCompanyBranchContactDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidCompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TBranchContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TBranchPrimaryEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TBranchSecondaryEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TBranchPrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TBranchSecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TBranchPrimaryPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TBranchSecondaryPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBranchContactDetailes", x => x.GuidCompanyBranchContactDetailsId);
                    table.ForeignKey(
                        name: "FK_CompanyBranchContactDetailes_CompanyBranches_GuidCompanyBranchId",
                        column: x => x.GuidCompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "GuidCompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranchContactDetailes_GuidCompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "GuidCompanyBranchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyBranchContactDetailes",
                schema: "dbo");
        }
    }
}
