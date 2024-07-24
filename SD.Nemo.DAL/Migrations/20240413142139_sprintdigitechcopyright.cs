using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class sprintdigitechcopyright : Migration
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
                    PinCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressDetailes", x => x.AddressId);
                });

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
                name: "CustomFormulas",
                schema: "dbo",
                columns: table => new
                {
                    CustomFormulaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomFormulaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomFormulas", x => x.CustomFormulaId);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                schema: "dbo",
                columns: table => new
                {
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentCode = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                schema: "dbo",
                columns: table => new
                {
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    NomineeType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "ItInvestmentSections",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentSectionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvestmentSectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentSections", x => x.ItInvestmentSectionsId);
                });

            migrationBuilder.CreateTable(
                name: "ItOtherSourcesOfIncomeHeads",
                schema: "dbo",
                columns: table => new
                {
                    ItOtherSourcesOfIncomeHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OtherSourcesOfIncomeHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItOtherSourcesOfIncomeHeads", x => x.ItOtherSourcesOfIncomeHeadId);
                });

            migrationBuilder.CreateTable(
                name: "LeavesTypes",
                schema: "dbo",
                columns: table => new
                {
                    LeavesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaveTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LeaveDisplayname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeavesTypes", x => x.LeavesTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Loans",
                schema: "dbo",
                columns: table => new
                {
                    LoanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoanName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PerquisitesRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loans", x => x.LoanId);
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
                name: "PayHeads",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    PayHeadTemplateDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplates", x => x.PayHeadTemplateId);
                });

            migrationBuilder.CreateTable(
                name: "PerquisitesHeads",
                schema: "dbo",
                columns: table => new
                {
                    PerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PerquisitesHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerquisitesDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerquisitesHeads", x => x.PerquisitesHeadId);
                });

            migrationBuilder.CreateTable(
                name: "ReimbursementsHeads",
                schema: "dbo",
                columns: table => new
                {
                    ReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimbursementHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReimbursementDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaximumReimbursableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReimbursementsHeads", x => x.ReimbursementsHeadId);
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilityFinancialYears", x => x.UtilityFinancialYearId);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                schema: "dbo",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyCode = table.Column<int>(type: "int", nullable: false),
                    CompanyGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateFormat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateFieldSeperator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                    table.ForeignKey(
                        name: "FK_Companies_CompanyGroups_CompanyGroupId",
                        column: x => x.CompanyGroupId,
                        principalSchema: "dbo",
                        principalTable: "CompanyGroups",
                        principalColumn: "CompanyGroupId",
                        onDelete: ReferentialAction.Restrict);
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
                name: "ItInvestmentOptions",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentOptionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItInvestmentSectionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvestmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentOptions", x => x.ItInvestmentOptionsId);
                    table.ForeignKey(
                        name: "FK_ItInvestmentOptions_ItInvestmentSections_ItInvestmentSectionsId",
                        column: x => x.ItInvestmentSectionsId,
                        principalSchema: "dbo",
                        principalTable: "ItInvestmentSections",
                        principalColumn: "ItInvestmentSectionsId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeavesPolicies",
                schema: "dbo",
                columns: table => new
                {
                    LeavesPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeavesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoOfLeavesAllowed = table.Column<int>(type: "int", nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeavesPolicies", x => x.LeavesPolicyId);
                    table.ForeignKey(
                        name: "FK_LeavesPolicies_LeavesTypes_LeavesTypeId",
                        column: x => x.LeavesTypeId,
                        principalSchema: "dbo",
                        principalTable: "LeavesTypes",
                        principalColumn: "LeavesTypeId",
                        onDelete: ReferentialAction.Cascade);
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
                name: "BonusRules",
                schema: "dbo",
                columns: table => new
                {
                    BonusRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BonusRuleLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BonusRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusRules", x => x.BonusRuleId);
                    table.ForeignKey(
                        name: "FK_BonusRules_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GratuityRules",
                schema: "dbo",
                columns: table => new
                {
                    GratuituRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxGratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NoOfDaysToCalculate = table.Column<int>(type: "int", nullable: false),
                    NoOfDaysInMonth = table.Column<int>(type: "int", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GratuityRuleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EligibilityLimitInYears = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GratuityRules", x => x.GratuituRuleId);
                    table.ForeignKey(
                        name: "FK_GratuityRules_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PayHeadDetails",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadDetails", x => x.PayHeadDetailId);
                    table.ForeignKey(
                        name: "FK_PayHeadDetails_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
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
                    PayHeadIdToCalculatePercentOn = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadCalculationBasedOnFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomFormulaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadTemplateDetails", x => x.PayHeadTemplateDetailsId);
                    table.ForeignKey(
                        name: "FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId",
                        column: x => x.CustomFormulaId,
                        principalSchema: "dbo",
                        principalTable: "CustomFormulas",
                        principalColumn: "CustomFormulaId",
                        onDelete: ReferentialAction.Cascade);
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
                name: "CompanyBranches",
                schema: "dbo",
                columns: table => new
                {
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompanyBranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrencyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CompanyBranches_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalSchema: "dbo",
                        principalTable: "Currencies",
                        principalColumn: "CurrencyId",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.CreateTable(
                name: "PayHeadCalculations",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadCalculationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadCalculationBasedOnFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomFormulaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadCalculations", x => x.PayHeadCalculationId);
                    table.ForeignKey(
                        name: "FK_PayHeadCalculations_CustomFormulas_CustomFormulaId",
                        column: x => x.CustomFormulaId,
                        principalSchema: "dbo",
                        principalTable: "CustomFormulas",
                        principalColumn: "CustomFormulaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadCalculations_PayHeadDetails_PayHeadDetailId",
                        column: x => x.PayHeadDetailId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadDetails",
                        principalColumn: "PayHeadDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadCalculations_PayHeads_PayHeadId",
                        column: x => x.PayHeadId,
                        principalSchema: "dbo",
                        principalTable: "PayHeads",
                        principalColumn: "PayHeadId",
                        onDelete: ReferentialAction.Restrict);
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
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeBasicDetailes",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DesignationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeBasicDetailes_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalSchema: "dbo",
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Esirules",
                schema: "dbo",
                columns: table => new
                {
                    EsiRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EsiEffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsiDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EsiEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EsiSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EsiSalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IncludeEmployerContributionInCtc = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Esirules", x => x.EsiRulesId);
                    table.ForeignKey(
                        name: "FK_Esirules_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Esirules_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabourWelfares",
                schema: "dbo",
                columns: table => new
                {
                    LabourWelfareId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LabourWelfareEmployeeContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LabourWelfareEmployerContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LabourWelfareDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LabourWelfareStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabourWelfares", x => x.LabourWelfareId);
                    table.ForeignKey(
                        name: "FK_LabourWelfares_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LabourWelfares_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PayHeadGroupMappings",
                schema: "dbo",
                columns: table => new
                {
                    PayHeadGroupMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayHeadGroupMappings", x => x.PayHeadGroupMappingId);
                    table.ForeignKey(
                        name: "FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PayHeadGroupMappings_PayHeadGroups_PayHeadGroupId",
                        column: x => x.PayHeadGroupId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadGroups",
                        principalColumn: "PayHeadGroupId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pfrules",
                schema: "dbo",
                columns: table => new
                {
                    PfRulesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PfEmployeeContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerContributionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfEmployerPensionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PfSalaryBasis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludeEmployerContributionInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludeEdliInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    IncludePfAdminChargesInCtcCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    OverridePfEmployeeLevel = table.Column<bool>(type: "bit", nullable: false),
                    PfsalaryLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pfrules", x => x.PfRulesId);
                    table.ForeignKey(
                        name: "FK_Pfrules_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pfrules_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfessionalTaxes",
                schema: "dbo",
                columns: table => new
                {
                    ProfessionalTaxId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxDeductionCycle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalTaxes", x => x.ProfessionalTaxId);
                    table.ForeignKey(
                        name: "FK_ProfessionalTaxes_CompanyBranches_CompanyBranchId",
                        column: x => x.CompanyBranchId,
                        principalSchema: "dbo",
                        principalTable: "CompanyBranches",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowedLeaves",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeAllowedLeavesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeavesPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAllowedLeaves", x => x.EmployeeAllowedLeavesId);
                    table.ForeignKey(
                        name: "FK_EmployeeAllowedLeaves_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeAllowedLeaves_LeavesPolicies_LeavesPolicyId",
                        column: x => x.LeavesPolicyId,
                        principalSchema: "dbo",
                        principalTable: "LeavesPolicies",
                        principalColumn: "LeavesPolicyId",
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
                    LeavesAvailed = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    CancelledCheque = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeCtcs",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CtcAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeCtcs", x => x.EmployeeCtcId);
                    table.ForeignKey(
                        name: "FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId",
                        column: x => x.PayHeadTemplateId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadTemplates",
                        principalColumn: "PayHeadTemplateId",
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeEsiDetails",
                columns: table => new
                {
                    EmployeeEsiDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeEsiEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludeEsiEmployerContributionInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEsiDetails", x => x.EmployeeEsiDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeEsiDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeGratuities",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeGratuityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    gratuityLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    gratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployerMaxGratuityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    yearsServed = table.Column<int>(type: "int", nullable: false),
                    monthsServed = table.Column<int>(type: "int", nullable: false),
                    OverrideMaxGratutityAmount = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GratuituRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeGratuities", x => x.EmployeeGratuityId);
                    table.ForeignKey(
                        name: "FK_EmployeeGratuities_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeGratuities_GratuityRules_GratuituRuleId",
                        column: x => x.GratuituRuleId,
                        principalSchema: "dbo",
                        principalTable: "GratuityRules",
                        principalColumn: "GratuituRuleId",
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeLoanPayments",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLoanPayementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoanTenure = table.Column<int>(type: "int", nullable: false),
                    InstallmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LoanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLoanPayments", x => x.EmployeeLoanPayementId);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanPayments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanPayments_Loans_LoanId",
                        column: x => x.LoanId,
                        principalSchema: "dbo",
                        principalTable: "Loans",
                        principalColumn: "LoanId",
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
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeePerquisites",
                schema: "dbo",
                columns: table => new
                {
                    EmployeePerquisiteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PerquisitesHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ValueOfPerquisitesAsPerRule = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountRecoveredFromEmployee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountChargableToTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePerquisites", x => x.EmployeePerquisiteId);
                    table.ForeignKey(
                        name: "FK_EmployeePerquisites_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeePerquisites_PerquisitesHeads_PerquisitesHeadId",
                        column: x => x.PerquisitesHeadId,
                        principalSchema: "dbo",
                        principalTable: "PerquisitesHeads",
                        principalColumn: "PerquisitesHeadId",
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
                    EmployeePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeePfDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeePfDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeePfApplicable = table.Column<bool>(type: "bit", nullable: false),
                    EmployeePfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludeEdliInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfAdminChargesInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    IncludePfEmployerContributionInCtcOverruleCompanyValue = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeePfDetails", x => x.EmployeePfDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeePfDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeReimbursements",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeReimbursementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimbursementsHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReimbursementAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BillNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProofImage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeReimbursements", x => x.EmployeeReimbursementId);
                    table.ForeignKey(
                        name: "FK_EmployeeReimbursements_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeReimbursements_ReimbursementsHeads_ReimbursementsHeadId",
                        column: x => x.ReimbursementsHeadId,
                        principalSchema: "dbo",
                        principalTable: "ReimbursementsHeads",
                        principalColumn: "ReimbursementsHeadId",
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "EmployeeVpfDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeVpfDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeVpfEffectiveDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeVpfFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeVpfAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeVpfPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeVpfDetails", x => x.EmployeeVpfDetailsId);
                    table.ForeignKey(
                        name: "FK_EmployeeVpfDetails_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItHomeLoanRepayments",
                schema: "dbo",
                columns: table => new
                {
                    ItHomeLoanRepaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeclaredPrincipalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualPrincipalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeclaredInterestPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInterestPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LenderPan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPropertySelfOccupied = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItHomeLoanRepayments", x => x.ItHomeLoanRepaymentId);
                    table.ForeignKey(
                        name: "FK_ItHomeLoanRepayments_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItHomeLoanRepayments_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItHouseRents",
                schema: "dbo",
                columns: table => new
                {
                    ItHouseRentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RentalPeriodFrom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RentalPeriodTo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeclaredRentPerMonth = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualRentPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LandlordName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LandlordPan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetroOrNonMetroCity = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItHouseRents", x => x.ItHouseRentId);
                    table.ForeignKey(
                        name: "FK_ItHouseRents_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItInvestmentAmounts",
                schema: "dbo",
                columns: table => new
                {
                    ItInvestmentAmountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ItInvestmentOptionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeclaredInvestmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInvestmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeclaredEligibleForDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualEligibleForDeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItInvestmentAmounts", x => x.ItInvestmentAmountId);
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId");
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_ItInvestmentOptions_ItInvestmentOptionsId",
                        column: x => x.ItInvestmentOptionsId,
                        principalSchema: "dbo",
                        principalTable: "ItInvestmentOptions",
                        principalColumn: "ItInvestmentOptionsId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItInvestmentAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItOtherSourcesOfIncomeAmounts",
                schema: "dbo",
                columns: table => new
                {
                    ItOtherSourcesOfIncomeAmountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItOtherSourcesOfIncomeHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OtheSourcesOfIncomeDeclaredAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtheSourcesOfIncomeActualAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItOtherSourcesOfIncomeAmounts", x => x.ItOtherSourcesOfIncomeAmountId);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeads_ItOtherSourcesOfIncomeHeadId",
                        column: x => x.ItOtherSourcesOfIncomeHeadId,
                        principalSchema: "dbo",
                        principalTable: "ItOtherSourcesOfIncomeHeads",
                        principalColumn: "ItOtherSourcesOfIncomeHeadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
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
                    LeaveEncashmentAmountExemptions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "ProfessionalTaxSlabs",
                schema: "dbo",
                columns: table => new
                {
                    ProfessionalTaxSlabId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfessionalTaxSlabFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessioanlTaxGrossSalarySlab = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxBasisFixedOrPercent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProfessionalTaxPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalTaxSlabs", x => x.ProfessionalTaxSlabId);
                    table.ForeignKey(
                        name: "FK_ProfessionalTaxSlabs_ProfessionalTaxes_ProfessionalTaxId",
                        column: x => x.ProfessionalTaxId,
                        principalSchema: "dbo",
                        principalTable: "ProfessionalTaxes",
                        principalColumn: "ProfessionalTaxId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeLeavesTakens",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLeavesTakenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeAllowedLeavesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoOfLeavesTaken = table.Column<int>(type: "int", nullable: false),
                    DateOfLeave = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLeavesTakens", x => x.EmployeeLeavesTakenId);
                    table.ForeignKey(
                        name: "FK_EmployeeLeavesTakens_EmployeeAllowedLeaves_EmployeeAllowedLeavesId",
                        column: x => x.EmployeeAllowedLeavesId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeAllowedLeaves",
                        principalColumn: "EmployeeAllowedLeavesId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeCtcDetails",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeCtcDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeCtcId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeCtcDetails", x => x.EmployeeCtcDetailId);
                    table.ForeignKey(
                        name: "FK_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId",
                        column: x => x.EmployeeCtcId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeCtcs",
                        principalColumn: "EmployeeCtcId",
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
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    EmployeeNomineeTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomineePercentOfShare = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    table.ForeignKey(
                        name: "FK_EmployeeNominees_EmployeeNomineeTypes_EmployeeNomineeTypeId",
                        column: x => x.EmployeeNomineeTypeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeNomineeTypes",
                        principalColumn: "EmployeeNomineeTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeLoanRecoveries",
                schema: "dbo",
                columns: table => new
                {
                    EmployeeLoanRecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeLoanPayementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayHeadDeductionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfReceipt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstallmentDue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AmountRecovered = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeLoanRecoveries", x => x.EmployeeLoanRecoveryId);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId",
                        column: x => x.EmployeeLoanPayementId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeLoanPayments",
                        principalColumn: "EmployeeLoanPayementId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId",
                        column: x => x.PayHeadDeductionId,
                        principalSchema: "dbo",
                        principalTable: "PayHeadDetails",
                        principalColumn: "PayHeadDetailId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItRentalIncomes",
                schema: "dbo",
                columns: table => new
                {
                    ItRentalIncomeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UtilityFinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItHomeLoanRepaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnnualRentRecd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MunicipalTaxesPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StandardDeductionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItRentalIncomes", x => x.ItRentalIncomeId);
                    table.ForeignKey(
                        name: "FK_ItRentalIncomes_EmployeeBasicDetailes_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "dbo",
                        principalTable: "EmployeeBasicDetailes",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItRentalIncomes_ItHomeLoanRepayments_ItHomeLoanRepaymentId",
                        column: x => x.ItHomeLoanRepaymentId,
                        principalSchema: "dbo",
                        principalTable: "ItHomeLoanRepayments",
                        principalColumn: "ItHomeLoanRepaymentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItRentalIncomes_UtilityFinancialYears_UtilityFinancialYearId",
                        column: x => x.UtilityFinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "UtilityFinancialYears",
                        principalColumn: "UtilityFinancialYearId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonusRules_PayHeadId",
                schema: "dbo",
                table: "BonusRules",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyGroupId",
                schema: "dbo",
                table: "Companies",
                column: "CompanyGroupId");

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
                name: "IX_CompanyBranches_CurrencyId",
                schema: "dbo",
                table: "CompanyBranches",
                column: "CurrencyId");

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
                name: "IX_EmployeeAllowedLeaves_EmployeeId",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAllowedLeaves_LeavesPolicyId",
                schema: "dbo",
                table: "EmployeeAllowedLeaves",
                column: "LeavesPolicyId");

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
                name: "IX_EmployeeBasicDetailes_CompanyBranchId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_CompanyId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeBasicDetailes_DesignationId",
                schema: "dbo",
                table: "EmployeeBasicDetailes",
                column: "DesignationId");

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
                name: "IX_EmployeeCtcDetails_EmployeeCtcId",
                schema: "dbo",
                table: "EmployeeCtcDetails",
                column: "EmployeeCtcId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_EmployeeId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCtcs_PayHeadTemplateId",
                schema: "dbo",
                table: "EmployeeCtcs",
                column: "PayHeadTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEducationDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeEducationDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEsiDetails_EmployeeId",
                table: "EmployeeEsiDetails",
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
                name: "IX_EmployeeGratuities_EmployeeId",
                schema: "dbo",
                table: "EmployeeGratuities",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeGratuities_GratuituRuleId",
                schema: "dbo",
                table: "EmployeeGratuities",
                column: "GratuituRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentificationProofs_EmployeeId",
                schema: "dbo",
                table: "EmployeeIdentificationProofs",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId",
                schema: "dbo",
                table: "EmployeeLeavesTakens",
                column: "EmployeeAllowedLeavesId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanPayments_EmployeeId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanPayments_LoanId",
                schema: "dbo",
                table: "EmployeeLoanPayments",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_EmployeeLoanPayementId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "EmployeeLoanPayementId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLoanRecoveries_PayHeadDeductionId",
                schema: "dbo",
                table: "EmployeeLoanRecoveries",
                column: "PayHeadDeductionId");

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
                name: "IX_EmployeeNominees_EmployeeNomineeTypeId",
                schema: "dbo",
                table: "EmployeeNominees",
                column: "EmployeeNomineeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePerquisites_EmployeeId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePerquisites_PerquisitesHeadId",
                schema: "dbo",
                table: "EmployeePerquisites",
                column: "PerquisitesHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePersonalDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeePersonalDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePfDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeePfDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeReimbursements_EmployeeId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeReimbursements_ReimbursementsHeadId",
                schema: "dbo",
                table: "EmployeeReimbursements",
                column: "ReimbursementsHeadId");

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
                name: "IX_EmployeeVpfDetails_EmployeeId",
                schema: "dbo",
                table: "EmployeeVpfDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Esirules_CompanyBranchId",
                schema: "dbo",
                table: "Esirules",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Esirules_CompanyId",
                schema: "dbo",
                table: "Esirules",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_GratuityRules_PayHeadId",
                schema: "dbo",
                table: "GratuityRules",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHomeLoanRepayments_EmployeeId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHomeLoanRepayments_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItHomeLoanRepayments",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ItHouseRents_EmployeeId",
                schema: "dbo",
                table: "ItHouseRents",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_EmployeeId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_ItInvestmentOptionsId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "ItInvestmentOptionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentAmounts_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItInvestmentAmounts",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ItInvestmentOptions_ItInvestmentSectionsId",
                schema: "dbo",
                table: "ItInvestmentOptions",
                column: "ItInvestmentSectionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_EmployeeId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeadId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "ItOtherSourcesOfIncomeHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItOtherSourcesOfIncomeAmounts",
                column: "UtilityFinancialYearId");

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
                name: "IX_ItRentalIncomes_EmployeeId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItRentalIncomes_ItHomeLoanRepaymentId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "ItHomeLoanRepaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_ItRentalIncomes_UtilityFinancialYearId",
                schema: "dbo",
                table: "ItRentalIncomes",
                column: "UtilityFinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_LabourWelfares_CompanyBranchId",
                schema: "dbo",
                table: "LabourWelfares",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_LabourWelfares_CompanyId",
                schema: "dbo",
                table: "LabourWelfares",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_LeavesPolicies_LeavesTypeId",
                schema: "dbo",
                table: "LeavesPolicies",
                column: "LeavesTypeId");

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

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadCalculations_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "CustomFormulaId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadCalculations_PayHeadDetailId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "PayHeadDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadCalculations_PayHeadId",
                schema: "dbo",
                table: "PayHeadCalculations",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadDetails_PayHeadId",
                schema: "dbo",
                table: "PayHeadDetails",
                column: "PayHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_CompanyBranchId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadGroupMappings_PayHeadGroupId",
                schema: "dbo",
                table: "PayHeadGroupMappings",
                column: "PayHeadGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PayHeadTemplateDetails_CustomFormulaId",
                schema: "dbo",
                table: "PayHeadTemplateDetails",
                column: "CustomFormulaId");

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
                name: "IX_Pfrules_CompanyBranchId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Pfrules_CompanyId",
                schema: "dbo",
                table: "Pfrules",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalTaxes_CompanyBranchId",
                schema: "dbo",
                table: "ProfessionalTaxes",
                column: "CompanyBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalTaxSlabs_ProfessionalTaxId",
                schema: "dbo",
                table: "ProfessionalTaxSlabs",
                column: "ProfessionalTaxId");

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
                name: "BonusRules",
                schema: "dbo");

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
                name: "Departments",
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
                name: "EmployeeCtcDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeEducationDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeEsiDetails");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyContactDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeGratuities",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeIdentificationProofs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeLeavesTakens",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeLoanRecoveries",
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
                name: "EmployeePerquisites",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeePersonalDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeePfDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeReimbursements",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeRoles");

            migrationBuilder.DropTable(
                name: "EmployeeStatutoryIdentityNos",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeVpfDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Esirules",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItHouseRents",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItInvestmentAmounts",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItOtherSourcesOfIncomeAmounts",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItPreviousEmployments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItRentalIncomes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LabourWelfares",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MinimumWages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MinimumWagesCategories",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadCalculations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadGroupMappings",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadTemplateDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Pfrules",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ProfessionalTaxSlabs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "EmployeeCtcs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "GratuityRules",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeAllowedLeaves",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeLoanPayments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeFamilyDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeNomineeTypes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PerquisitesHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReimbursementsHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItInvestmentOptions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItOtherSourcesOfIncomeHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItHomeLoanRepayments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Locations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadDetails",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadGroups",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CustomFormulas",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ProfessionalTaxes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeadTemplates",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeavesPolicies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Loans",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItInvestmentSections",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "EmployeeBasicDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "UtilityFinancialYears",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LocationTypes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PayHeads",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LeavesTypes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CompanyBranches",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Designations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AddressDetailes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Companies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Currencies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CompanyGroups",
                schema: "dbo");
        }
    }
}
