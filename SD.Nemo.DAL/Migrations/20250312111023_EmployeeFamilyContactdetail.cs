using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeFamilyContactdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EmergencyContactNumber",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmergencyContactNumber",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes");

            migrationBuilder.DropColumn(
                name: "Remark",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes");
        }
    }
}
