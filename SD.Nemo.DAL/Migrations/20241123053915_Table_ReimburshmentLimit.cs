using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Table_ReimburshmentLimit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "ReimburshmentMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "ReimburshmentMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "ReimburshmentMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "ReimburshmentMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ReimburshmentLimits",
                schema: "dbo",
                columns: table => new
                {
                    ReimburshmentLimitsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LimitAmmount = table.Column<int>(type: "int", nullable: true),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimburshmentMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimburshmentLimits", x => x.ReimburshmentLimitsId);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimits_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReimburshmentLimits_ReimburshmentMasters_ReimburshmentMasterId",
                        column: x => x.ReimburshmentMasterId,
                        principalSchema: "dbo",
                        principalTable: "ReimburshmentMasters",
                        principalColumn: "ReimburshmentMasterId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimits_DesignationId",
                schema: "dbo",
                table: "ReimburshmentLimits",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReimburshmentLimits_ReimburshmentMasterId",
                schema: "dbo",
                table: "ReimburshmentLimits",
                column: "ReimburshmentMasterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReimburshmentLimits",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "ReimburshmentMasters");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "ReimburshmentMasters");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "ReimburshmentMasters");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "ReimburshmentMasters");
        }
    }
}
