using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class IncludeInSalarySlipcolumninpayhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncludeInSalarySlip",
                schema: "dbo",
                table: "PayHeads",
                type: "nvarchar(max)",
                nullable: true);
      
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncludeInSalarySlip",
                schema: "dbo",
                table: "PayHeads");

           
        }
    }
}
