using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblchangesdatype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TypeOfRegularization",
                table: "AttendanceRegularizationRequests",
                newName: "RegularizationTypeName");

            migrationBuilder.AddColumn<string>(
                name: "CheckType",
                table: "AttendanceRegularizationRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckType",
                table: "AttendanceRegularizationRequests");

            migrationBuilder.RenameColumn(
                name: "RegularizationTypeName",
                table: "AttendanceRegularizationRequests",
                newName: "TypeOfRegularization");
        }
    }
}
