using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveshiftFromEmployeeMovment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeMovements_Shifts_ShiftID",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeMovements_ShiftID",
                schema: "dbo",
                table: "EmployeeMovements");

            migrationBuilder.DropColumn(
                name: "ShiftID",
                schema: "dbo",
                table: "EmployeeMovements");

            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
          
            migrationBuilder.AddColumn<Guid>(
                name: "ShiftID",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMovements_ShiftID",
                schema: "dbo",
                table: "EmployeeMovements",
                column: "ShiftID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeMovements_Shifts_ShiftID",
                schema: "dbo",
                table: "EmployeeMovements",
                column: "ShiftID",
                principalSchema: "dbo",
                principalTable: "Shifts",
                principalColumn: "ShiftID",
                onDelete: ReferentialAction.Cascade);

          
        }
    }
}
