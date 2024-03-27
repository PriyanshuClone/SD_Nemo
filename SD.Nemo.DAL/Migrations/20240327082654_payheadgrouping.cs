using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payheadgrouping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadGroups",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoundedOff = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadGroups", x => x.PayHeadGroupId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadGroups",
                schema: "dbo");
        }
    }
}
