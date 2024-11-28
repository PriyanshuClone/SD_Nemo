using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblleavesettingmaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveSettingMasters",
                schema: "dbo",
                columns: table => new
                {
                    LeaveSettingMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1001, 1"),
                    ProbationPeriod = table.Column<int>(type: "int", nullable: false),
                    RegularLeaveAccrual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProbationLeaveAccrual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AccrualFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccrualDay = table.Column<int>(type: "int", nullable: false),
                    ProRatedAccrual = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveSettingMasters", x => x.LeaveSettingMasterId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveSettingMasters",
                schema: "dbo");
        }
    }
}
