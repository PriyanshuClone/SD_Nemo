using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addFK_EmployeeleaveDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<Guid>(
            name: "LeavetypeId",
            schema: "dbo",
            table: "EmployeeleaveDetails",
            type: "uniqueidentifier",
            nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeleaveDetails_LeavetypeId",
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
                principalColumn: "LeavetypeId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
