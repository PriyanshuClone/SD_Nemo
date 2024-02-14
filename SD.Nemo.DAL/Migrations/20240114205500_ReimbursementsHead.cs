using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ReimbursementsHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "PayHeadDeductions",
                newName: "PayHeadDeductions",
                newSchema: "dbo");

            migrationBuilder.CreateTable(
                name: "TblReimbursementsHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TReimbursementHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TReimbursementDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DMaximumReimbursableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblReimbursementsHeads", x => x.GuidReimbursementsHeadId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblReimbursementsHeads",
                schema: "dbo");

            migrationBuilder.RenameTable(
                name: "PayHeadDeductions",
                schema: "dbo",
                newName: "PayHeadDeductions");
        }
    }
}
