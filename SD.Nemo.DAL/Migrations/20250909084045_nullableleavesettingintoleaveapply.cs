using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class nullableleavesettingintoleaveapply : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

 

            migrationBuilder.AlterColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

        

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId");

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys");

           

            migrationBuilder.AlterColumn<Guid>(
                name: "LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);



            migrationBuilder.AddForeignKey(
                name: "FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId",
                schema: "dbo",
                table: "LeaveApplys",
                column: "LeaveSettingMasterId",
                principalSchema: "dbo",
                principalTable: "LeaveSettingMasters",
                principalColumn: "LeaveSettingMasterId",
                onDelete: ReferentialAction.Cascade);

          
        }
    }
}
