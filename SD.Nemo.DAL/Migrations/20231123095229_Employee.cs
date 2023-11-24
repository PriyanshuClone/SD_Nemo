using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class Employee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblAddressDetailes",
                schema: "dbo",
                columns: table => new
                {
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    guidLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PincCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblAddressDetailes", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "TblEmployeeBasicDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationId = table.Column<int>(type: "int", nullable: false),
                    EmployeeFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeeBasicDetailes", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_TblEmployeeBasicDetailes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeBankDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeBankDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountNumber = table.Column<int>(type: "int", nullable: false),
                    Ifsccode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MicrCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountHolderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bank = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancelledCheque = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBankDetailes", x => x.EmployeeBankDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeBankDetailes_TblEmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "TblEmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeFamilys",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MemberRelation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DtMemberDob = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nominee = table.Column<bool>(type: "bit", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "TblEmployeeContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeContactDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtensionNo = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblEmployeeContactDetailes", x => x.EmployeeContactDetailsId);
                    table.ForeignKey(
                        name: "FK_TblEmployeeContactDetailes_TblEmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "TblEmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeFamilyDetailes",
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
                    table.PrimaryKey("PK_EmployeeFamilyDetailes", x => x.EmployeeContactDetailsFamilyId);
                    table.ForeignKey(
                        name: "FK_EmployeeFamilyDetailes_EmployeeFamilys_EmployeeFamilyId",
                        column: x => x.EmployeeFamilyId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeFamilys",
                        principalColumn: "EmployeeFamilyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBankDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "EmployeeId");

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

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "TblEmployeeBasicDetailes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TblEmployeeContactDetailes_EmployeeId",
                schema: "dbo",
                table: "TblEmployeeContactDetailes",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyBranches_TblAddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId",
                principalSchema: "dbo",
                principalTable: "TblAddressDetailes",
                principalColumn: "AddressId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyBranches_TblAddressDetailes_AddressId",
                schema: "dbo",
                table: "CompanyBranches");

            migrationBuilder.DropTable(
                name: "EmployeeBankDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblAddressDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblEmployeeContactDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilys",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TblEmployeeBasicDetailes",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_CompanyBranches_AddressId",
                schema: "dbo",
                table: "CompanyBranches");
        }
    }
}
