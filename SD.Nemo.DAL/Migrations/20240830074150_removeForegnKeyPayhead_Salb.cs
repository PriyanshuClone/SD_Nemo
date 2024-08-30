using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removeForegnKeyPayhead_Salb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeadSlabs_PayHeads_PayHeadId",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropIndex(
                name: "IX_PayHeadSlabs_PayHeadId",
                schema: "dbo",
                table: "PayHeadSlabs");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "PayHeadSlabs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
        }
    }
}
