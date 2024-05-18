using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class employeectc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcDetails_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCtcDetails_PayHeads_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeCtcDetails_PayHeadId",
                schema: "dbo",
                table: "EmployeeCtcDetails");
        }
    }
}
