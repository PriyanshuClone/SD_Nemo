using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addpending : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
            name: "RequestStatus",
            table: "LeaveApplys",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "Pending",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LeaveSettingMasterId",
                table: "LeaveApplys",
                type: "int",
                nullable: true, 
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: false);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<string>(
            name: "RequestStatus",
            table: "LeaveApplys",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: false,
            oldDefaultValue: "Pending");

            migrationBuilder.AlterColumn<int>(
                name: "LeaveSettingMasterId",
                table: "LeaveApplys",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
