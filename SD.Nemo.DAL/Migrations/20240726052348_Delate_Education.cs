using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Delate_Education : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                 onDelete: ReferentialAction.Cascade); 
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
