using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveColummn_EmployeeContactDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkEmailId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<string>(
                name: "WorkEmailId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
