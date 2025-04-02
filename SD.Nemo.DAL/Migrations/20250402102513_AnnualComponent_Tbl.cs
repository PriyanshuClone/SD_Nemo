using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AnnualComponent_Tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.CreateTable(
                name: "AnnualComponents",
                schema: "dbo",
                columns: table => new
                {
                    AnnualComponentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Bonus = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PujaBonus = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LeaveEncashment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Mediclaim = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InterestOnLoan = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    VehicleRunningMaintenance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusMonth = table.Column<int>(type: "int", nullable: true),
                    PujaBonusMonth = table.Column<int>(type: "int", nullable: true),
                    LeaveEncashmentMonth = table.Column<int>(type: "int", nullable: true),
                    MediclaimMonth = table.Column<int>(type: "int", nullable: true),
                    InterestOnLoanMonth = table.Column<int>(type: "int", nullable: true),
                    VehicleRunningMaintenanceMonth = table.Column<int>(type: "int", nullable: true),
                    Statust = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualComponents", x => x.AnnualComponentsId);
                    table.ForeignKey(
                        name: "FK_AnnualComponents_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.DropTable(
                name: "AnnualComponents",
                schema: "dbo");

          
        }
    }
}
