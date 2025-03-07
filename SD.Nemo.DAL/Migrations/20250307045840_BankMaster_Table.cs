using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class BankMaster_Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankMasters",
                schema: "dbo",
                columns: table => new
                {
                    BankMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortBankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SwiftCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrencyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankMasters", x => x.BankMasterId);
                    table.ForeignKey(
                        name: "FK_BankMasters_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalSchema: "dbo",
                        principalTable: "Currencies",
                        principalColumn: "CurrencyId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BankMasters_Locations_CityId",
                        column: x => x.CityId,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BankMasters_Locations_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankMasters_Locations_StateId",
                        column: x => x.StateId,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"),
                column: "MenuPath",
                value: "/reimbursement/ReimbursementLimitComponent");

            migrationBuilder.CreateIndex(
                name: "IX_BankMasters_CityId",
                schema: "dbo",
                table: "BankMasters",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_BankMasters_CountryId",
                schema: "dbo",
                table: "BankMasters",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_BankMasters_CurrencyId",
                schema: "dbo",
                table: "BankMasters",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_BankMasters_StateId",
                schema: "dbo",
                table: "BankMasters",
                column: "StateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankMasters",
                schema: "dbo");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "MenuMasters",
                keyColumn: "MenuID",
                keyValue: new Guid("b557182d-0b0e-4119-b177-153a22ef9b3a"),
                column: "MenuPath",
                value: "/reimbursement/ReimbursementLimitComponen");
        }
    }
}
