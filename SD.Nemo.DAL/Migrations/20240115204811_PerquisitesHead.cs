using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PerquisitesHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblPerquisitesHeads",
                schema: "dbo",
                columns: table => new
                {
                    GuidPerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TPerquisitesHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TPerquisitesDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NStatus = table.Column<int>(type: "int", nullable: false),
                    DtRecordUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DtRecordInsertedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuidRecordInsertedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidRecordUpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblPerquisitesHeads", x => x.GuidPerquisitesHeadId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblPerquisitesHeads",
                schema: "dbo");
        }
    }
}
