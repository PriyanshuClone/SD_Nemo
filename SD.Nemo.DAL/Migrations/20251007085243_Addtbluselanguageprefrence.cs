using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Addtbluselanguageprefrence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserLanguagePreferences",
                schema: "dbo",
                columns: table => new
                {
                    UserLanguagePreferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrimaryLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SecondaryLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLanguagePreferences", x => x.UserLanguagePreferenceId);
                    table.ForeignKey(
                        name: "FK_UserLanguagePreferences_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_UserLanguagePreferences_Languages_PrimaryLanguageId",
                        column: x => x.PrimaryLanguageId,
                        principalSchema: "dbo",
                        principalTable: "Languages",
                        principalColumn: "LanguageId");
                    table.ForeignKey(
                        name: "FK_UserLanguagePreferences_Languages_SecondaryLanguageId",
                        column: x => x.SecondaryLanguageId,
                        principalSchema: "dbo",
                        principalTable: "Languages",
                        principalColumn: "LanguageId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguagePreferences_EmployeeId",
                schema: "dbo",
                table: "UserLanguagePreferences",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguagePreferences_PrimaryLanguageId",
                schema: "dbo",
                table: "UserLanguagePreferences",
                column: "PrimaryLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguagePreferences_SecondaryLanguageId",
                schema: "dbo",
                table: "UserLanguagePreferences",
                column: "SecondaryLanguageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserLanguagePreferences",
                schema: "dbo");
        }
    }
}
