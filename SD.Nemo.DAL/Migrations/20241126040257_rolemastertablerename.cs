using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class rolemastertablerename : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeRoles_RoleMasters_RoleID",
                table: "EmployeeRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_MenuRoleMappings_RoleMasters_RoleID",
                schema: "dbo",
                table: "MenuRoleMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleMasters",
                schema: "dbo",
                table: "RoleMasters");

            migrationBuilder.RenameTable(
                name: "RoleMasters",
                schema: "dbo",
                newName: "Role",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Role",
                schema: "dbo",
                table: "Role",
                column: "RoleID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeRoles_Role_RoleID",
                table: "EmployeeRoles",
                column: "RoleID",
                principalSchema: "dbo",
                principalTable: "Role",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MenuRoleMappings_Role_RoleID",
                schema: "dbo",
                table: "MenuRoleMappings",
                column: "RoleID",
                principalSchema: "dbo",
                principalTable: "Role",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeRoles_Role_RoleID",
                table: "EmployeeRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_MenuRoleMappings_Role_RoleID",
                schema: "dbo",
                table: "MenuRoleMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Role",
                schema: "dbo",
                table: "Role");

            migrationBuilder.RenameTable(
                name: "Role",
                schema: "dbo",
                newName: "RoleMasters",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleMasters",
                schema: "dbo",
                table: "RoleMasters",
                column: "RoleID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeRoles_RoleMasters_RoleID",
                table: "EmployeeRoles",
                column: "RoleID",
                principalSchema: "dbo",
                principalTable: "RoleMasters",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MenuRoleMappings_RoleMasters_RoleID",
                schema: "dbo",
                table: "MenuRoleMappings",
                column: "RoleID",
                principalSchema: "dbo",
                principalTable: "RoleMasters",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
