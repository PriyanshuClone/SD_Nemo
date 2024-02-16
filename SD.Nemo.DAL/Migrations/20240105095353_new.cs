using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class @new : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "AddressDetailes",
                schema: "dbo",
                columns: table => new
                {
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    guidLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PinCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressDetailes", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                schema: "dbo",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateFormat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateFieldSeperator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                schema: "dbo",
                columns: table => new
                {
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.DesignationId);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeNomineeTypes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeNomineeTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomineeType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeNomineeTypes", x => x.EmployeeNomineeTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PayHeads",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayHeadFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadCalculationBasedOnFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GuidPayHeadIdToCalculatePercentOn = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CalculatePercentOnCtc = table.Column<bool>(type: "bit", nullable: true),
                    PayHeadAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PayHeadType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeads", x => x.PayHeadId);
                });

            migrationBuilder.CreateTable(
                name: "PayHeadTemplates",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplates", x => x.PayHeadTemplateId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UtilityFinancialYears",
                schema: "dbo",
                columns: table => new
                {
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FinancialYearStarts = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FinancialYearEnds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilityFinancialYears", x => x.UtilityFinancialYearId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyBranches",
                schema: "dbo",
                columns: table => new
                {
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompanyBranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBranches", x => x.CompanyBranchId);
                    table.ForeignKey(
                        name: "FK_CompanyBranches_AddressDetailes_AddressId",
                        column: x => x.AddressId,
                        principalSchema: "dbo",
                        principalTable: "AddressDetailes",
                        principalColumn: "AddressId");
                    table.ForeignKey(
                        name: "FK_CompanyBranches_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DesignationId = table.Column<int>(type: "int", nullable: false),
                    EmployeeFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBasicDetailes", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Employees_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeClaims_Employees_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_EmployeeLogins_Employees_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PayHeadTemplateDetails",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadTemplateDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplateDetails", x => x.PayHeadTemplateDetailsId);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_EmployeeRoles_Employees_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "dbo",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "dbo",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyBranchContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    CompanyBranchContactDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryEmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryEmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBranchContactDetailes", x => x.CompanyBranchContactDetailId);
                    table.ForeignKey(
                        name: "FK_CompanyBranchContactDetailes_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "CompanyTaxDeductors",
                schema: "dbo",
                columns: table => new
                {
                    CompanyTaxDeductorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaxDeductorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxDeductorFatherName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxDeductorDesignation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxDeductorMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxDeductorEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyTaxDeductors", x => x.CompanyTaxDeductorId);
                    table.ForeignKey(
                        name: "FK_CompanyTaxDeductors_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAttendances",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AttendanceMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentDays = table.Column<int>(type: "int", nullable: false),
                    AbsentDays = table.Column<int>(type: "int", nullable: false),
                    Holidays = table.Column<int>(type: "int", nullable: false),
                    WeekOffDays = table.Column<int>(type: "int", nullable: false),
                    CompOffDays = table.Column<int>(type: "int", nullable: false),
                    LeavesAvailed = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAttendances", x => x.EmployeeAttendanceId);
                    table.ForeignKey(
                        name: "FK_EmployeeAttendances_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeBankDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeBankDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                        name: "FK_EmployeeBankDetailes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeContactDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeContactDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkEmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalEmailId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkPhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtensionNo = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeContactDetailes", x => x.EmployeeContactDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeeContactDetailes_AddressDetailes_AddressId",
                        column: x => x.AddressId,
                        principalSchema: "dbo",
                        principalTable: "AddressDetailes",
                        principalColumn: "AddressId");
                    table.ForeignKey(
                        name: "FK_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeEducationDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeEducationDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmployeeQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeYearOfPassing = table.Column<int>(type: "int", nullable: true),
                    EmployeeBoardOrUniversity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePercentageSecured = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeCgpasecured = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeCertificateImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeMarksheetImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEducationDetails", x => x.EmployeeEducationDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeFamilyDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MemberRelation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeFamilyDetailes", x => x.EmployeeFamilyId);
                    table.ForeignKey(
                        name: "FK_EmployeeFamilyDetailes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeIdentificationProofs",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeIdentificationProofId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeIdentificationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeIdentificationNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeIdentificationProofImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeIdentificationProofs", x => x.EmployeeIdentificationProofId);
                    table.ForeignKey(
                        name: "FK_EmployeeIdentificationProofs_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeMonthlyPays",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeMonthlyPayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidEmployeeCtcdetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeMonthlyPays", x => x.EmployeeMonthlyPayId);
                    table.ForeignKey(
                        name: "FK_EmployeeMonthlyPays_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeePersonalDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeePersonalDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeDob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EmployeeNationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeBloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePersonalDetails", x => x.EmployeePersonalDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeePersonalDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeStatutoryIdentityNos",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeStatutoryIdentityNoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeePanno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeePfno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeUanno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeEsino = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeStatutoryIdentityNos", x => x.EmployeeStatutoryIdentityNoId);
                    table.ForeignKey(
                        name: "FK_EmployeeStatutoryIdentityNos_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItPreviousEmployments",
                schema: "dbo",
                columns: table => new
                {
                    ItPreviousEmploymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncomeAfterExemptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncomeTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProfessionalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployeePfamount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LeaveEncashmentAmountExemptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItPreviousEmployments", x => x.ItPreviousEmploymentId);
                    table.ForeignKey(
                        name: "FK_ItPreviousEmployments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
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

            migrationBuilder.CreateTable(
                name: "EmployeeNominees",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeNomineeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomineePercentOfShare = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeNominees", x => x.EmployeeNomineeId);
                    table.ForeignKey(
                        name: "FK_EmployeeNominees_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeNominees_EmployeeFamilyDetailes_EmployeeFamilyId",
                        column: x => x.EmployeeFamilyId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeFamilyDetailes",
                        principalColumn: "EmployeeFamilyId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranchContactDetailes_CompanyBranchId",
                schema: "dbo",
                table: "CompanyBranchContactDetailes",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_AddressId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBranches_CompanyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyStatutoryIdentities_CompanyBranchId",
                schema: "dbo",
                table: "CompanyStatutoryIdentities",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyTaxDeductors_CompanyBranchId",
                schema: "dbo",
                table: "CompanyTaxDeductors",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendances_EmployeeId",
                schema: "dbo",
                table: "EmployeeAttendances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBankDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeBankDetailes",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeClaims_UserId",
                table: "EmployeeClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_AddressId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeContactDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeContactDetailes",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEducationDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyContactDetailes_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeFamilyContactDetailes",
                column: "EmployeeFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeFamilyDetailes_EmployeeId",
                schema: "dbo",
                table: "EmployeeFamilyDetailes",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentificationProofs_EmployeeId",
                schema: "dbo",
                table: "EmployeeIdentificationProofs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLogins_UserId",
                table: "EmployeeLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMonthlyPays_EmployeeId",
                schema: "dbo",
                table: "EmployeeMonthlyPays",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeNominees_EmployeeFamilyId",
                schema: "dbo",
                table: "EmployeeNominees",
                column: "EmployeeFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeNominees_EmployeeId",
                schema: "dbo",
                table: "EmployeeNominees",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePersonalDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeePersonalDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeRoles_RoleId",
                table: "EmployeeRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "dbo",
                table: "Employees",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "dbo",
                table: "Employees",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeStatutoryIdentityNos_EmployeeId",
                schema: "dbo",
                table: "EmployeeStatutoryIdentityNos",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItPreviousEmployments_EmployeeId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItPreviousEmployments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItPreviousEmployments",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_PayHeadTemplateId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "PayHeadTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "dbo",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CompanyBranchContactDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CompanyStatutoryIdentities",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CompanyTaxDeductors",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Designations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeAttendances",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeBankDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeClaims");

            migrationBuilder.DropTable(
                name: "EmployeeContactDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeEducationDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyContactDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeIdentificationProofs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeLogins");

            migrationBuilder.DropTable(
                name: "EmployeeMonthlyPays",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeNominees",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeNomineeTypes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeePersonalDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeRoles");

            migrationBuilder.DropTable(
                name: "EmployeeStatutoryIdentityNos",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItPreviousEmployments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadTemplateDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "CompanyBranches",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "UtilityFinancialYears",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadTemplates",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AddressDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Companies",
                schema: "dbo");
        }
    }
}
