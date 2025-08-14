using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class ShiftMasteronDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.CreateTable(
                name: "Shifts",
                schema: "dbo",
                columns: table => new
                {
                    ShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTimeGracePeriod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTimeGracePeriod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkDuration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HalfDayDuration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaximumBreakDuration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaximumNumberOfBreak = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AutoClockOut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.ShiftID);
                });

           

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.DropTable(
                name: "Shifts",
                schema: "dbo");

           
        }
    }
}
