using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class EmployeeMom_ChgMomomentTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<long>(
                name: "MovementTimeUnix",
                schema: "dbo",
                table: "EmployeeMovements",
                type: "bigint",
                nullable: false,
                defaultValue: 0);


            migrationBuilder.Sql(@"
                UPDATE dbo.EmployeeMovements 
                SET MovementTimeUnix = DATEDIFF(SECOND, '1970-01-01', MovementTime)");


            migrationBuilder.DropColumn(
                name: "MovementTime",
                schema: "dbo",
                table: "EmployeeMovements");


            migrationBuilder.RenameColumn(
                name: "MovementTimeUnix",
                schema: "dbo",
                table: "EmployeeMovements",
                newName: "MovementTime");



        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
          


            migrationBuilder.AddColumn<DateTime>(
              name: "MovementTimeOld",
              schema: "dbo",
              table: "EmployeeMovements",
              type: "datetime2",
              nullable: false,
              defaultValueSql: "GETDATE()");


            migrationBuilder.Sql(@"
                UPDATE dbo.EmployeeMovements 
                SET MovementTimeOld = DATEADD(SECOND, MovementTime, '1970-01-01')");

            migrationBuilder.DropColumn(
                name: "MovementTime",
                schema: "dbo",
                table: "EmployeeMovements");


            migrationBuilder.RenameColumn(
                name: "MovementTimeOld",
                schema: "dbo",
                table: "EmployeeMovements",
                 newName: "MovementTime");

        }
    }
}
