using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveColumnFromLeaveTypeMaster : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidLeave",
                schema: "dbo",
                table: "LeaveTypeMasters");

            migrationBuilder.RenameColumn(
                name: "ProbationPeriod",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "TotalEntitled");

            migrationBuilder.AlterColumn<byte>(
                name: "ProRatedAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalEntitled",
                schema: "dbo",
                table: "LeaveTypeMasters",
                newName: "ProbationPeriod");

            migrationBuilder.AlterColumn<int>(
                name: "ProRatedAccrual",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AddColumn<int>(
                name: "PaidLeave",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "int",
                nullable: true);
        }
    }
}
