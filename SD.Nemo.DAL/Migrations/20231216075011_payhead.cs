using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class payhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeads",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayHeadFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadCalculationBasedOnFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuidPayHeadIdToCalculatePercentOn = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CalculatePercentOnCtc = table.Column<bool>(type: "bit", nullable: true),
                    PayHeadAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PayHeadType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeads", x => x.PayHeadId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeads",
                schema: "dbo");
        }
    }
}
