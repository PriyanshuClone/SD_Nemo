using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddUniqueConstraintToDesignationName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.AlterColumn<string>(
                name: "DesignationName",
                schema: "dbo",
                table: "Designations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Designations_DesignationName",
                schema: "dbo",
                table: "Designations",
                column: "DesignationName",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Designations_DesignationName",
                schema: "dbo",
                table: "Designations");

           

            

            

            migrationBuilder.AlterColumn<string>(
                name: "DesignationName",
                schema: "dbo",
                table: "Designations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
