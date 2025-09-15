using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeavesPolicies_LeavesTypes_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeavesTypes",
                schema: "dbo",
                table: "LeavesTypes");

            migrationBuilder.RenameTable(
                name: "LeavesTypes",
                schema: "dbo",
                newName: "LeavesType",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeavesType",
                schema: "dbo",
                table: "LeavesType",
                column: "LeavesTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeavesPolicies_LeavesType_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies",
                column: "LeavesTypeId",
                principalSchema: "dbo",
                principalTable: "LeavesType",
                principalColumn: "LeavesTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeavesPolicies_LeavesType_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LeavesType",
                schema: "dbo",
                table: "LeavesType");

            migrationBuilder.RenameTable(
                name: "LeavesType",
                schema: "dbo",
                newName: "LeavesTypes",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LeavesTypes",
                schema: "dbo",
                table: "LeavesTypes",
                column: "LeavesTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeavesPolicies_LeavesTypes_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies",
                column: "LeavesTypeId",
                principalSchema: "dbo",
                principalTable: "LeavesTypes",
                principalColumn: "LeavesTypeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
