using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class deletePayhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId",
                principalSchema: "dbo",
                principalTable: "PayHeadGroups",
                principalColumn: "PayHeadGroupId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads");

            migrationBuilder.AddForeignKey(
                name: "FK_PayHeads_PayHeadGroups_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeads",
                column: "PayHeadGroupId",
                principalSchema: "dbo",
                principalTable: "PayHeadGroups",
                principalColumn: "PayHeadGroupId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
