using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RenameTotalEntitledToPaidLeave : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalEntitled",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "PaidLeave");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaidLeave",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "TotalEntitled");
        }
    }
}
