using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeBasicDetail_GoupLeader : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Group",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                newName: "GroupLeader");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GroupLeader",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                newName: "Group");
        }
    }
}
