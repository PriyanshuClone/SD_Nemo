using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddColumnOvertimeEmployeAttendence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "NormalDayOvertime",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeekOfDayOvetime",
                schema: "dbo",
                table: "EmployeeAttendances",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NormalDayOvertime",
                schema: "dbo",
                table: "EmployeeAttendances");

            migrationBuilder.DropColumn(
                name: "WeekOfDayOvetime",
                schema: "dbo",
                table: "EmployeeAttendances");
        }
    }
}
