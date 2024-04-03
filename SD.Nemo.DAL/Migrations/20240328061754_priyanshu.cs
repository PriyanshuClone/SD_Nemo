using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class priyanshu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //    migrationBuilder.DropColumn(
            //        name: "RecordInsertedBy",
            //        schema: "dbo",
            //        table: "ReimbursementsHeads");

            //    migrationBuilder.DropColumn(
            //        name: "RecordInsertedOn",
            //        schema: "dbo",
            //        table: "ReimbursementsHeads");

            //    migrationBuilder.DropColumn(
            //        name: "RecordUpdatedBy",
            //        schema: "dbo",
            //        table: "ReimbursementsHeads");

            //    migrationBuilder.DropColumn(
            //        name: "RecordUpdatedOn",
            //        schema: "dbo",
            //        table: "ReimbursementsHeads");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedBy",
            //    schema: "dbo",
            //    table: "PerquisitesHeads");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedOn",
            //    schema: "dbo",
            //    table: "PerquisitesHeads");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedBy",
            //    schema: "dbo",
            //    table: "PerquisitesHeads");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedOn",
            //    schema: "dbo",
            //    table: "PerquisitesHeads");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedBy",
            //    schema: "dbo",
            //    table: "EmployeeReimbursements");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedOn",
            //    schema: "dbo",
            //    table: "EmployeeReimbursements");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedBy",
            //    schema: "dbo",
            //    table: "EmployeeReimbursements");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedOn",
            //    schema: "dbo",
            //    table: "EmployeeReimbursements");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedBy",
            //    schema: "dbo",
            //    table: "EmployeePerquisites");

            //migrationBuilder.DropColumn(
            //    name: "RecordInsertedOn",
            //    schema: "dbo",
            //    table: "EmployeePerquisites");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedBy",
            //    schema: "dbo",
            //    table: "EmployeePerquisites");

            //migrationBuilder.DropColumn(
            //    name: "RecordUpdatedOn",
            //    schema: "dbo",
            //    table: "EmployeePerquisites");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyName",
                schema: "dbo",
                table: "CompanyBranches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "CompanyGroups",
                schema: "dbo",
                columns: table => new
                {
                    CompanyGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyGroups", x => x.CompanyGroupId);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                schema: "dbo",
                columns: table => new
                {
                    CurrencyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrencyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrencySymbol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.CurrencyId);
                });

            migrationBuilder.CreateTable(
                name: "LocationTypes",
                schema: "dbo",
                columns: table => new
                {
                    LocationTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationTypes", x => x.LocationTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MinimumWagesCategories",
                schema: "dbo",
                columns: table => new
                {
                    MinimumWagesCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumWagesCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinimumWagesCategories", x => x.MinimumWagesCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "PayHeadGroups",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoundedOff = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadGroups", x => x.PayHeadGroupId);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                schema: "dbo",
                columns: table => new
                {
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LocationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PinCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.LocationId);
                    table.ForeignKey(
                        name: "FK_Locations_LocationTypes_LocationTypeId",
                        column: x => x.LocationTypeId,
                        principalSchema: "dbo",
                        principalTable: "LocationTypes",
                        principalColumn: "LocationTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MinimumWages",
                schema: "dbo",
                columns: table => new
                {
                    MinimumWagesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinWages = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinimumWages", x => x.MinimumWagesId);
                    table.ForeignKey(
                        name: "FK_MinimumWages_Locations_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationTypeId",
                schema: "dbo",
                table: "Locations",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MinimumWages_LocationId",
                schema: "dbo",
                table: "MinimumWages",
                column: "LocationId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Companies_CompanyGroups_CompanyGroupId",
            //    schema: "dbo",
            //    table: "Companies",
            //    column: "CompanyGroupId",
            //    principalSchema: "dbo",
            //    principalTable: "CompanyGroups",
            //    principalColumn: "CompanyGroupId",
            //    onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyGroups_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropTable(
                name: "CompanyGroups",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Currencies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MinimumWages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MinimumWagesCategories",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadGroups",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Locations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LocationTypes",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CurrencyName",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyGroupId",
                schema: "dbo",
                table: "Companies");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "ReimbursementsHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "PerquisitesHeads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeeReimbursements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordInsertedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RecordInsertedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "RecordUpdatedBy",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecordUpdatedOn",
                schema: "dbo",
                table: "EmployeePerquisites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
