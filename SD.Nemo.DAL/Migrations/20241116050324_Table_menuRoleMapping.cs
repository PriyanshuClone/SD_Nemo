using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_menuRoleMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenuRoleMappings",
                schema: "dbo",
                columns: table => new
                {
                    MenuRoleMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MenuID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuRoleMappings", x => x.MenuRoleMappingId);
                    table.ForeignKey(
                        name: "FK_MenuRoleMappings_MenuMasters_MenuID",
                        column: x => x.MenuID,
                        principalSchema: "dbo",
                        principalTable: "MenuMasters",
                        principalColumn: "MenuID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MenuRoleMappings_RoleMasters_RoleID",
                        column: x => x.RoleID,
                        principalSchema: "dbo",
                        principalTable: "RoleMasters",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuRoleMappings_MenuID",
                schema: "dbo",
                table: "MenuRoleMappings",
                column: "MenuID");

            migrationBuilder.CreateIndex(
                name: "IX_MenuRoleMappings_RoleID",
                schema: "dbo",
                table: "MenuRoleMappings",
                column: "RoleID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuRoleMappings",
                schema: "dbo");
        }
    }
}
