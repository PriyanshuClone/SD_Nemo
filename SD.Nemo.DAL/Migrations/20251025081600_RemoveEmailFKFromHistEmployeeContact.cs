using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveEmailFKFromHistEmployeeContact : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hist_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_Hist_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Hist_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                column: "Email");

            migrationBuilder.AddForeignKey(
                name: "FK_Hist_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "Hist_EmployeeContactDetailes",
                column: "Email",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
