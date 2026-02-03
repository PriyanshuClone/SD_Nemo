using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class FaceRecognitionRemoveShiftId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeFaceDetails_Shifts_ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeFaceDetails_ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFaceDetails_ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                column: "ShiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeFaceDetails_Shifts_ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                column: "ShiftId",
                principalSchema: "dbo",
                principalTable: "Shifts",
                principalColumn: "ShiftID");
        }
    }
}
