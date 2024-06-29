using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class removefield_templatedetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PayHeadValue",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
