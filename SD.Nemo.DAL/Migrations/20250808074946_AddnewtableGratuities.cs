using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class AddnewtableGratuities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Gratuities",
                schema: "dbo",
                columns: table => new
                {
                    GratuityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicePeriod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GratuityRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gratuities", x => x.GratuityId);
                    table.ForeignKey(
                        name: "FK_Gratuities_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gratuities_GratuityRules_GratuityRuleId",
                        column: x => x.GratuityRuleId,
                        principalSchema: "dbo",
                        principalTable: "GratuityRules",
                        principalColumn: "GratuituRuleId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gratuities_EmployeeId",
                schema: "dbo",
                table: "Gratuities",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Gratuities_GratuityRuleId",
                schema: "dbo",
                table: "Gratuities",
                column: "GratuityRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeBankDetailes",
                principalColumn: "EmployeeBankDetailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries");

            migrationBuilder.DropTable(
                name: "Gratuities",
                schema: "dbo");

            migrationBuilder.AlterColumn<Guid>(
                name: "EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "dbo",
                table: "LeaveTypeMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId",
                schema: "dbo",
                table: "Salaries",
                column: "EmployeeBankDetailId",
                principalSchema: "dbo",
                principalTable: "EmployeeBankDetailes",
                principalColumn: "EmployeeBankDetailId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
