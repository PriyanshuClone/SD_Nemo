using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addedcolumninCompanystaturitytable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.AddColumn<string>(
                name: "EIDNumber",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TradeNumber",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.DropColumn(
                name: "EIDNumber",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");

            migrationBuilder.DropColumn(
                name: "TradeNumber",
                schema: "dbo",
                table: "CompanyStatutoryIdentities");
        }
    }
}
