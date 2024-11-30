using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addcolumn_EmployeeContactDeatil : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "Email");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_Employees_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContactDetailes_Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "dbo",
                table: "EmployeeContactDetailes");

           
        }
    }
}
