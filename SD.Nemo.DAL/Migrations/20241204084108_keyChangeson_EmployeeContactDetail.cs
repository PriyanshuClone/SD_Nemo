using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class keyChangeson_EmployeeContactDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "nvarchar(256)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "Email",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Email",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "Email",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
