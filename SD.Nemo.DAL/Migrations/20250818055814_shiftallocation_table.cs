using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class shiftallocation_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            

            migrationBuilder.CreateTable(
                name: "ShiftAllocations",
                schema: "dbo",
                columns: table => new
                {
                    ShiftAllocationID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ShiftID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftAllocations", x => x.ShiftAllocationID);
                    table.ForeignKey(
                        name: "FK_ShiftAllocations_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_ShiftAllocations_Shifts_ShiftID",
                        column: x => x.ShiftID,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID",
                        onDelete: ReferentialAction.Cascade);
                });

           

          

            migrationBuilder.CreateIndex(
                name: "IX_ShiftAllocations_EmployeeId",
                schema: "dbo",
                table: "ShiftAllocations",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftAllocations_ShiftID",
                schema: "dbo",
                table: "ShiftAllocations",
                column: "ShiftID");

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.DropTable(
                name: "ShiftAllocations",
                schema: "dbo");

            

          
        }
    }
}
