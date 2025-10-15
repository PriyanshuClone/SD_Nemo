using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tableGroupTenantMappling : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateTable(
                name: "GroupTenantMappings",
                schema: "dbo",
                columns: table => new
                {
                    GroupTenantMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    TenantSchema = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupTenant = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupTenantMappings", x => x.GroupTenantMappingId);
                    table.ForeignKey(
                        name: "FK_GroupTenantMappings_Employees_Email",
                        column: x => x.Email,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Email",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupTenantMappings_Email",
                schema: "dbo",
                table: "GroupTenantMappings",
                column: "Email");

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.DropTable(
                name: "GroupTenantMappings",
                schema: "dbo");

          
        }
    }
}
