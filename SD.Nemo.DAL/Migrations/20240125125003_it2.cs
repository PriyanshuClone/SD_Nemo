using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class it2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ItRentalIncomes_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "GuidItHomeLoanRepaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "GuidItHomeLoanRepaymentId",
                principalSchema: "dbo",
                principalTable: "ItHomeLoanRepayments",
                principalColumn: "GuidItHomeLoanRepaymentId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItRentalIncomes_ItHomeLoanRepayments_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes");

            migrationBuilder.DropIndex(
                name: "IX_ItRentalIncomes_GuidItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes");
        }
    }
}
