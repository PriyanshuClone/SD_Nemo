using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class addedkiosktable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeFaceDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeFaceDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceSouceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ShiftId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FaceDescriptor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeFaceDetails", x => x.EmployeeFaceDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeFaceDetails_EmployeeAttendanceSources_EmployeeAttendanceSouceId",
                        column: x => x.EmployeeAttendanceSouceId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAttendanceSources",
                        principalColumn: "EmployeeAttendanceSouceId");
                    table.ForeignKey(
                        name: "FK_EmployeeFaceDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeFaceDetails_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalSchema: "dbo",
                        principalTable: "Shifts",
                        principalColumn: "ShiftID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFaceDetails_EmployeeAttendanceSouceId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                column: "EmployeeAttendanceSouceId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFaceDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFaceDetails_ShiftId",
                schema: "dbo",
                table: "EmployeeFaceDetails",
                column: "ShiftId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeFaceDetails",
                schema: "dbo");
        }
    }
}
