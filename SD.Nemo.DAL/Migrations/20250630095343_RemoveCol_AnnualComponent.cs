using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class RemoveCol_AnnualComponent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bonus",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "BonusMonth",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "InterestOnLoan",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "InterestOnLoanMonth",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "LeaveEncashment",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "LeaveEncashmentMonth",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "Mediclaim",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "MediclaimMonth",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "PujaBonus",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "PujaBonusMonth",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "VehicleRunningMaintenance",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.RenameColumn(
                name: "VehicleRunningMaintenanceMonth",
                schema: "dbo",
                table: "AnnualComponents",
                newName: "Month");

            migrationBuilder.AddColumn<Guid>(
                name: "PayHeadId",
                schema: "dbo",
                table: "AnnualComponents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AnnualComponents_PayHeadId",
                schema: "dbo",
                table: "AnnualComponents",
                column: "PayHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualComponents_PayHeads_PayHeadId",
                schema: "dbo",
                table: "AnnualComponents",
                column: "PayHeadId",
                principalSchema: "dbo",
                principalTable: "PayHeads",
                principalColumn: "PayHeadId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualComponents_PayHeads_PayHeadId",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropIndex(
                name: "IX_AnnualComponents_PayHeadId",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.DropColumn(
                name: "PayHeadId",
                schema: "dbo",
                table: "AnnualComponents");

            migrationBuilder.RenameColumn(
                name: "Month",
                schema: "dbo",
                table: "AnnualComponents",
                newName: "VehicleRunningMaintenanceMonth");

            migrationBuilder.AddColumn<decimal>(
                name: "Bonus",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BonusMonth",
                schema: "dbo",
                table: "AnnualComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestOnLoan",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InterestOnLoanMonth",
                schema: "dbo",
                table: "AnnualComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LeaveEncashment",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LeaveEncashmentMonth",
                schema: "dbo",
                table: "AnnualComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Mediclaim",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MediclaimMonth",
                schema: "dbo",
                table: "AnnualComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PujaBonus",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PujaBonusMonth",
                schema: "dbo",
                table: "AnnualComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VehicleRunningMaintenance",
                schema: "dbo",
                table: "AnnualComponents",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
