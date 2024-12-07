using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class tblleaverequeststatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveRequestStatuses",
                schema: "dbo",
                columns: table => new
                {
                    LeaveRequestid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1001, 1"),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegularizationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    leaveRequestStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequestStatuses", x => x.LeaveRequestid);
                    table.ForeignKey(
                        name: "FK_LeaveRequestStatuses_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveRequestStatuses_RegularizationTypeMasters_RegularizationTypeId",
                        column: x => x.RegularizationTypeId,
                        principalTable: "RegularizationTypeMasters",
                        principalColumn: "RegularizationTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_EmployeeId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequestStatuses_RegularizationTypeId",
                schema: "dbo",
                table: "LeaveRequestStatuses",
                column: "RegularizationTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveRequestStatuses",
                schema: "dbo");
        }
    }
}
