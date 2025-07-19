using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removefKleavetype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

          

            migrationBuilder.DropIndex(
                name: "IX_EmployeeleaveDetails_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails");

            migrationBuilder.DropColumn(
             name: "LeavetypeId",
             schema: "dbo",
             table: "EmployeeleaveDetails");

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.AddColumn<int>(
                name: "LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
               name: "IX_EmployeeleaveDetailss_LeavetypeId",
               schema: "dbo",
               table: "EmployeeleaveDetails",
               column: "LeavetypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId",
                schema: "dbo",
                table: "EmployeeleaveDetails",
                column: "LeavetypeId",
                principalSchema: "dbo",
                principalTable: "LeaveTypeMasters",
                principalColumn: "LeavetypeId");
        }
    }
}
