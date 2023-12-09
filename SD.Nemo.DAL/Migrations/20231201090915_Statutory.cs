using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Statutory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_TblAddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBankDetailes_TblEmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeFamilyDetailes_EmployeeFamilys_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_TblEmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_TblEmployeeContactDetailes_TblEmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeContactDetailes");

            migrationBuilder.DropTable(
                name: "EmployeeFamilys",
                schema: "dbo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeFamilyDetailes",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeFamilyDetailes_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TblEmployeeContactDetailes",
                schema: "dbo",
                table: "TblEmployeeContactDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TblEmployeeBasicDetailes",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TblAddressDetailes",
                schema: "dbo",
                table: "TblAddressDetailes");

            migrationBuilder.DropColumn(
                name: "PersonalEmailId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropColumn(
                name: "SecondaryMobileNo",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropColumn(
                name: "WorkEmailId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropColumn(
                name: "WorkPhoneNo",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.RenameTable(
                name: "TblEmployeeContactDetailes",
                schema: "dbo",
                newName: "EmployeeContactDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "TblEmployeeBasicDetailes",
                schema: "dbo",
                newName: "EmployeeBasicDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "TblAddressDetailes",
                schema: "dbo",
                newName: "AddressDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameColumn(
                name: "PrimaryMobileNo",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                newName: "MemberRelation");

            migrationBuilder.RenameColumn(
                name: "EmployeeContactDetailsFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                newName: "EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_TblEmployeeContactDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                newName: "IX_EmployeeContactDetailes_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_TblEmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                newName: "IX_EmployeeBasicDetailes_CompanyId");

            migrationBuilder.AddColumn<string>(
                name: "MemberName",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "WorkEmailId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeFamilyDetailes",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeFamilyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeContactDetailes",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "EmployeeContactDetailsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeBasicDetailes",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "EmployeeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AddressDetailes",
                schema: "dbo",
                table: "AddressDetailes",
                column: "AddressId");

            migrationBuilder.CreateTable(
                name: "CompanyStatutoryIdentities",
                schema: "dbo",
                columns: table => new
                {
                    CompanyStatutoryIdentityNoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyPanNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyCinNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyPfNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyEsiNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyTanNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyTdsCircle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyAoCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyStatutoryIdentities", x => x.CompanyStatutoryIdentityNoId);
                    table.ForeignKey(
                        name: "FK_CompanyStatutoryIdentities_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeFamilyContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeContactDetailsFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeFamilyContactDetailes", x => x.EmployeeContactDetailsFamilyId);
                    table.ForeignKey(
                        name: "FK_EmployeeFamilyContactDetailes_EmployeeFamilyDetailes_EmployeeFamilyId",
                        column: x => x.EmployeeFamilyId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeFamilyDetailes",
                        principalColumn: "EmployeeFamilyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyStatutoryIdentities_CompanyBranchId",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyContactDetailes_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes",
                column: "EmployeeFamilyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_AddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "AddressDetailes",
                principalColumn: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBankDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContactDetailes_AddressDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "AddressDetailes",
                principalColumn: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeFamilyDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "EmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_AddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBankDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_AddressDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeFamilyDetailes_EmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropTable(
                name: "CompanyStatutoryIdentities",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyContactDetailes",
                schema: "dbo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeFamilyDetailes",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeFamilyDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeContactDetailes",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeContactDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeBasicDetailes",
                schema: "dbo",
                table: "EmployeeBasicDetailes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AddressDetailes",
                schema: "dbo",
                table: "AddressDetailes");

            migrationBuilder.DropColumn(
                name: "MemberName",
                schema: "dbo",
                table: "EmployeeFamilyDetailes");

            migrationBuilder.DropColumn(
                name: "AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes");

            migrationBuilder.RenameTable(
                name: "EmployeeContactDetailes",
                schema: "dbo",
                newName: "TblEmployeeContactDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo",
                newName: "TblEmployeeBasicDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AddressDetailes",
                schema: "dbo",
                newName: "TblAddressDetailes",
                newSchema: "dbo");

            migrationBuilder.RenameColumn(
                name: "MemberRelation",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                newName: "PrimaryMobileNo");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                newName: "EmployeeContactDetailsFamilyId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeContactDetailes_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeContactDetailes",
                newName: "IX_TblEmployeeContactDetailes_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes",
                newName: "IX_TblEmployeeBasicDetailes_CompanyId");

            migrationBuilder.AddColumn<string>(
                name: "PersonalEmailId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryMobileNo",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkEmailId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkPhoneNo",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WorkEmailId",
                schema: "dbo",
                table: "TblEmployeeContactDetailes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeCode",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeFamilyDetailes",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeContactDetailsFamilyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblEmployeeContactDetailes",
                schema: "dbo",
                table: "TblEmployeeContactDetailes",
                column: "EmployeeContactDetailsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblEmployeeBasicDetailes",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes",
                column: "EmployeeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblAddressDetailes",
                schema: "dbo",
                table: "TblAddressDetailes",
                column: "AddressId");

            migrationBuilder.CreateTable(
                name: "EmployeeFamilys",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MemberRelation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeFamilys", x => x.EmployeeFamilyId);
                    table.ForeignKey(
                        name: "FK_EmployeeFamilys_TblEmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "TblEmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyDetailes_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilys_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilys",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_TblAddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "TblAddressDetailes",
                principalColumn: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeBankDetailes_TblEmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "TblEmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeFamilyDetailes_EmployeeFamilys_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeFamilyId",
                principalSchema: "dbo",
                principalTable: "EmployeeFamilys",
                principalColumn: "EmployeeFamilyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TblEmployeeBasicDetailes_Companies_CompanyId",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes",
                column: "CompanyId",
                principalSchema: "dbo",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TblEmployeeContactDetailes_TblEmployeeBasicDetailes_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeContactDetailes",
                column: "EmployeeId",
                principalSchema: "dbo",
                principalTable: "TblEmployeeBasicDetailes",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
