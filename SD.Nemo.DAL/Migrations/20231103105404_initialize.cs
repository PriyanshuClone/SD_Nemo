using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class initialize : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GuidCompanyId",
                schema: "dbo",
                table: "Companies",
                newName: "guidCompanyId");

            migrationBuilder.CreateTable(
                name: "CompanyBranches",
                schema: "dbo",
                columns: table => new
                {
                    GuidCompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidCompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    guidAddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TCompanyBranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBranches", x => x.GuidCompanyBranchId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyBranches",
                schema: "dbo");

            migrationBuilder.RenameColumn(
                name: "guidCompanyId",
                schema: "dbo",
                table: "Companies",
                newName: "GuidCompanyId");
        }
    }
}
