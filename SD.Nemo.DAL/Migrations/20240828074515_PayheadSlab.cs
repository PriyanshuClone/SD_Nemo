using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PayheadSlab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayHeadSlabs",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadSlabId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SlabCalculationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartRange = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndRange = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SlabValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                   // PayHeadCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadSlabs", x => x.PayHeadSlabId);
                    //table.ForeignKey(
                    //    name: "FK_PayHeadSlabs_PayHeadCalculations_PayHeadCalculationId",
                    //    column: x => x.PayHeadCalculationId,
                    //    principalSchema: "dbo",
                    //    principalTable: "PayHeadCalculations",
                    //    principalColumn: "PayHeadCalculationId",
                    //    onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PayHeadSlabs_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_PayHeadSlabs_PayHeadCalculationId",
            //    schema: "dbo",
            //    table: "PayHeadSlabs",
            //    column: "PayHeadCalculationId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadSlabs_PayHeadId",
                schema: "dbo",
                table: "PayHeadSlabs",
                column: "PayHeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayHeadSlabs",
                schema: "dbo");
        }
    }
}
