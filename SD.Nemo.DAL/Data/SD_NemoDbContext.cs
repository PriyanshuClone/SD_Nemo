using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System.Reflection.Emit;

namespace SD.Nemo.DAL.Data
{
    public class SD_NemoDbContext : IdentityDbContext<Employee>
    {
        private readonly string _currentUserEmail;
        public readonly string __currentSchema;
        private readonly string _connectionString;
        public readonly ITenantProvider _tenantProvider;
        public readonly IUserProvider _userProvider;
        public SD_NemoDbContext(DbContextOptions<SD_NemoDbContext> options, ITenantProvider tenantProvider, IUserProvider userProvider) : base(options)
        {
            _userProvider = userProvider;
            _tenantProvider = tenantProvider;
            _currentUserEmail = _userProvider.GetCurrentUser();
            __currentSchema = _tenantProvider.GetCurrentTenantSchema();

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                throw new InvalidOperationException("DbContext must be configured externally via DI.");
            }

            // Configure MigrationsHistoryTable to be schema-aware
            var connString = optionsBuilder.Options
            .FindExtension<Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal.SqlServerOptionsExtension>()
            ?.ConnectionString;

            var isDesignTime = AppDomain.CurrentDomain.FriendlyName.Contains("ef");

            optionsBuilder.UseSqlServer(connString, sqlOptions =>
            {
                if (!isDesignTime && !string.IsNullOrWhiteSpace(__currentSchema))
                {
                    sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", __currentSchema);
                }
            });

        }
        public DbSet<Employee> Employees { get; set; }
        public new DbSet<Role> Roles { get; set; }
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<IdentityUserLogin<string>> EmployeeLogins { get; set; }
        public DbSet<IdentityUserClaim<string>> EmployeeClaims { get; set; }
        public new DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
        public DbSet<CompanyGroup> CompanyGroups { get; set; }
        public DbSet<AttendenceSource> AttendenceSources { get; set; }
        public DbSet<EmployeeAttendanceSource> EmployeeAttendanceSources { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyBranch> CompanyBranches { get; set; }
        public DbSet<AddressDetail> AddressDetails { get; set; }
        public DbSet<CompanyBranchContactDetail> CompanyBranchContactDetails { get; set; }
        public DbSet<EmployeeBasicDetail> EmployeeBasicDetails { get; set; }
        public DbSet<EmployeeContactDetail> EmployeeContactDetails { get; set; }
        public DbSet<EmployeeContactDetailsFamily> EmployeeFamilyContactDetails { get; set; }
        public DbSet<EmployeeBankDetail> EmployeeBankDetails { get; set; }
        public DbSet<EmployeeFamilyDetail> EmployeeFamilyDetails { get; set; }
        public DbSet<CompanyStatutoryIdentity> CompanyStatutoryIdentities { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<EmployeeEducationDetail> EmployeeEducationDetails { get; set; }
        public DbSet<EmployeePersonalDetail> EmployeePersonalDetails { get; set; }
        public DbSet<EmployeeIdentificationProof> EmployeeIdentificationProofs { get; set; }
        public DbSet<EmployeeAttendance> EmployeeAttendances { get; set; }
        public DbSet<PayHead> PayHeads { get; set; }
        public DbSet<PayHeadDetail> PayHeadDetails { get; set; }
        public DbSet<PayHeadTemplate> PayHeadTemplates { get; set; }
        public DbSet<PayHeadTemplateDetail> PayHeadTemplateDetails { get; set; }
        public DbSet<EmployeeMonthlyPay> EmployeeMonthlyPays { get; set; }
        public DbSet<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityNos { get; set; }
        public DbSet<CompanyTaxDeductor> CompanyTaxDeductors { get; set; }
        public DbSet<UtilityFinancialYear> UtilityFinancialYears { get; set; }
        public DbSet<ItPreviousEmployment> ItPreviousEmployments { get; set; }
        public DbSet<EmployeeNominee> EmployeeNominees { get; set; }
        public DbSet<EmployeeNomineeType> EmployeeNomineeTypes { get; set; }
        public DbSet<Esirule> Esirules { get; set; }
        public DbSet<Pfrule> Pfrules { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<EmployeeLoanPayment> EmployeeLoanPayments { get; set; }
        public DbSet<EmployeeLoanRecovery> EmployeeLoanRecoveries { get; set; }
        public DbSet<ItInvestmentSection> ItInvestmentSections { get; set; }
        public DbSet<ItInvestmentOption> ItInvestmentOptions { get; set; }
        public DbSet<ItInvestmentAmount> ItInvestmentAmounts { get; set; }
        public DbSet<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeads { get; set; }
        public DbSet<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmounts { get; set; }
        public DbSet<LabourWelfare> LabourWelfares { get; set; }
        public DbSet<EmployeeVpfDetail> EmployeeVpfDetails { get; set; }
        public DbSet<EmployeePfDetail> EmployeePfDetails { get; set; }
        public DbSet<ProfessionalTax> ProfessionalTaxes { get; set; }
        public DbSet<ProfessionalTaxSlab> ProfessionalTaxSlabs { get; set; }
        public DbSet<GratuityRule> GratuityRules { get; set; }
        public DbSet<EmployeeGratuity> EmployeeGratuities { get; set; }
        public DbSet<BonusRule> BonusRules { get; set; }
        public DbSet<LocationType> LocationTypes { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<MinimumWagesCategory> MinimumWagesCategories { get; set; }
        public DbSet<MinimumWages> MinimumWages { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<PayHeadGroup> PayHeadGroups { get; set; }
        public DbSet<PayHeadGroupMapping> PayHeadGroupMappings { get; set; }
        public DbSet<CustomFormula> CustomFormulas { get; set; }
        public DbSet<PayHeadCalculation> PayHeadCalculations { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<SalarySummary> SalarySummaries { get; set; }
        public DbSet<PayHeadTemplateMapping> PayHeadTemplateMappings { get; set; }
        public DbSet<SalaryDetail> SalaryDetails { get; set; }
        public DbSet<SalaryLoanRecovery> SalaryLoanRecoveries { get; set; }
        public DbSet<EmployeeLoanDue> EmployeeLoanDues { get; set; }
        public DbSet<MenuMaster> MenuMasters { get; set; }
        public DbSet<MenuRoleMapping> MenuRoleMappings { get; set; }
        public DbSet<PayHeadSlab> PayHeadSlabs { get; set; }
        public DbSet<PayHeadSlabMapping> PayHeadSlabMappings { get; set; }
        public DbSet<SalaryFreezing> SalaryFreezings { get; set; }
        public DbSet<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationProofs { get; set; }
        public DbSet<PfPreviousEmployeeDetail> PfPreviousEmployeeDetails { get; set; }
        public DbSet<EmployeeFaceDetail> EmployeeFaceDetails { get; set; }
        public DbSet<PFAndESIReport> PFAndESIReport { get; set; }

        public DbSet<EmployeeExtensionReport> EmployeeExtensionReport { get; set; }
        public DbSet<EmployeeReport> EmployeeReports { get; set; } // This will be mapped to the view
        public DbSet<EmployeeEsiDetail> EmployeeEsiDetails { get; set; }
        public DbSet<EmployeeCtc> EmployeeCtcs { get; set; }
        public DbSet<EmployeeCtcDetail> EmployeeCtcDetails { get; set; }
        public DbSet<ReimbursementsHead> ReimbursementsHeads { get; set; }
        public DbSet<EmployeeReimbursement> EmployeeReimbursements { get; set; }
        public DbSet<PerquisitesHead> PerquisitesHeads { get; set; }
        public DbSet<EmployeePerquisite> EmployeePerquisites { get; set; }
        public DbSet<ItHouseRent> ItHouseRents { get; set; }
        public DbSet<ItHomeLoanRepayment> ItHomeLoanRepayments { get; set; }
        public DbSet<ItRentalIncome> ItRentalIncomes { get; set; }
        public DbSet<EmployeeMovement> EmployeeMovements { get; set; }
        public DbSet<HolidayMaster> HolidayMasters { get; set; }
        public DbSet<AttendanceRegularizationRequest> AttendanceRegularizationRequests { get; set; }
        public DbSet<RegularizationTypeMaster> RegularizationTypeMasters { get; set; }
        public DbSet<ReimburshmentMaster> ReimburshmentMasters { get; set; }
        public DbSet<ReimburshmentLimits> ReimburshmentLimits { get; set; }
        public DbSet<LeaveTypeMaster> LeaveTypeMasters { get; set; }
        public DbSet<ReimbursementRequest> ReimbursementRequests { get; set; }
        public DbSet<ReimbursementRequestStatus> ReimbursementRequestStatuses { get; set; }
        public DbSet<BranchAddressDetail> BranchAddressDetails { get; set; }
        public DbSet<BonusParameter> BonusParameters { get; set; }
        public DbSet<EmployeeEligibiltyDetail> EmployeeEligibiltyDetails { get; set; }
        public DbSet<BonusCalculation> BonusCalculations { get; set; }
        public DbSet<BankMaster> BankMasters { get; set; }
        public DbSet<CompanySettings> CompanySetting { get; set; }
        public DbSet<LeaveApply> LeaveApplys { get; set; }
        public DbSet<EmployeeleaveDetail> EmployeeleaveDetails { get; set; }
        public DbSet<AnnualComponents> AnnualComponents { get; set; }
        public DbSet<EmployeeLoanRequest> employeeLoanRequests { get; set; }
        public DbSet<BonusFreezing> BonusFreezings { get; set; }

        public DbSet<ReimburshmentLimitsDesignation> ReimburshmentLimitsDesignations { get; set; }
        public DbSet<BonusDisbursement> BonusDisbursements { get; set; }
        public DbSet<EmployeeBonusDisbursmentDetail> EmployeeBonusDisbursmentDetails { get; set; }
        public DbSet<EmployeeBonusDisbursmentPartAmount> EmployeeBonusDisbursmentPartAmounts { get; set; }
        public DbSet<ArrearMaster> ArrearMasters { get; set; }
        public DbSet<EmployeeArrear> EmployeeArrears { get; set; }
        public DbSet<EmployeeArrearDetail> EmployeeArrearDetails { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Gratuity> Gratuities { get; set; }
        public DbSet<EmployeeTempBatch> EmployeeTempBatches { get; set; }
        public DbSet<ShiftAllocation> ShiftAllocations { get; set; }
        public DbSet<ShiftChangeAndSwap> ShiftChangeAndSwaps { get; set; }
        public DbSet<BranchOvertimeSetting> BranchOvertimeSettings { get; set; }
        public DbSet<EmployeeAttendanceSetup> EmployeeAttendanceSetups { get; set; }
        public DbSet<OvertimeDailyDetail> OvertimeDailyDetails { get; set; }
        public DbSet<OverTimeMonthlyDetail> OverTimeMonthlyDetails { get; set; }
        public DbSet<OnBoardstatus> OnBoardstatuses { get; set; }
        public DbSet<EmployeeFormStatus> EmployeeFormStatuses { get; set; }
        public DbSet<HRReview> HRReviews { get; set; }  
        public DbSet<AttendencePolicy> AttendencePolicies { get; set; }
        public DbSet<EmployeeAttendencepolicy> EmployeeAttendencepolicies { get; set; }
        public DbSet<InitialSetupStep> InitialSetupSteps { get; set; }
        public DbSet<InitialSetupStatus> InitialSetupStatuses { get; set; }
        public DbSet<ExternalApiConfig> ExternalApiConfigs { get; set; }
        public DbSet<SandBoxAPIRequest> SandBoxAPIRequests { get; set; }
        public DbSet<SandBoxAPIResponse> SandBoxAPIResponses { get; set; }
        public DbSet<TenantTDSSubscription> TenantTDSSubscriptions { get; set; }
        public DbSet<BranchLeaveEncashmentSetting> BranchLeaveEncashmentSettings { get; set; }
        public DbSet<LeaveYear> LeaveYears { get; set; }
        public DbSet<EmployeeLeaveEncashment> EmployeeLeaveEncashments { get; set; }
        public DbSet<BranchWeeklyoff> BranchWeeklyoffs { get; set; }
        public DbSet<ShiftWeeklyoff> ShiftWeeklyoffs { get; set; }
        public DbSet<EmployeeAttendanceDailyDetail> employeeAttendanceDailyDetails { get; set; }
        public DbSet<BranchProbationSetting> BranchProbationSettings { get; set; }
        public DbSet<GroupTenantMapping> GroupTenantMappings { get; set; }
        public DbSet<TDSStandardDeduction> TDSStandardDeductions { get; set; }
        public DbSet<TDSSlabsSetting> TDSSlabsSettings { get; set; }
        public DbSet<EmployeeTDSHeader> EmployeeTDSHeaders { get; set; }
        public DbSet<EmployeeTDSSchedule> EmployeeTDSSchedules { get; set; }
        public DbSet<ESICalculationMonthLimit> ESICalculationMonthLimits { get; set; }






        public DbSet<Language> Languages { get; set; }
        public DbSet<TranslationKey> TranslationKeys { get; set; }
        public DbSet<Translation> Translations { get; set; }

        public DbSet<UserLanguagePreference> UserLanguagePreferences { get; set; }

        public DbSet<Audit_EmployeeCTC> Audit_EmployeeCTCs { get; set; }


        public DbSet<Audit_EmployeeCtcDetail> Audit_EmployeeCtcDetails { get; set; }


        public DbSet<Audit_PayHeadTemplate> Audit_PayHeadTemplates { get; set; }
        public DbSet<Audit_PayHeadTemplateDetail> Audit_PayHeadTemplateDetails { get; set; }


        public DbSet<Audit_Employeepfdetail> Audit_Employeepfdetails { get; set; }
        public DbSet<Audit_Employeevpfdetail> Audit_Employeevpfdetails { get; set; }
        public DbSet<Audit_EmployeeEsiDetail> Audit_EmployeeEsiDetails { get; set; }
        public DbSet<Audit_AttendenceSource> Audit_AttendenceSources { get; set; }
        public DbSet<DataRetentionSetting>  DataRetentionSettings { get; set; }
        public DbSet<Hist_EmployeeContactDetailes> Hist_EmployeeContactDetailes { get; set; }
        public DbSet<Hist_EmployeeAttendance> Hist_EmployeeAttendances { get; set; }
        public DbSet<Hist_Employeemovement> Hist_Employeemovements { get; set; }
        public DbSet<Hist_Employeectc> Hist_Employeectcs { get; set; }

        public DbSet<Hist_EmployeeCtcDetail> Hist_EmployeeCtcDetails { get; set; }
        public DbSet<Hist_Salarydetails> Hist_Salarydetails { get; set; }
        public DbSet<Hist_Salary> Hist_Salaries { get; set; }

        

        public DbSet<ResponsiblityMaster> ResponsiblityMasters { get; set; }
        public DbSet<ResponsiblityArchMapping> ResponsiblityArchMappings { get; set; }
        public DbSet<EmployeeResponsblityMapping> EmployeeResponsblityMappings { get; set; }








        protected override void OnModelCreating(ModelBuilder builder)
        {
            string __currentSchema = _tenantProvider.GetCurrentTenantSchema();
            Console.WriteLine($"🔧 OnModelCreating: Schema = {__currentSchema}");
            builder.HasDefaultSchema(__currentSchema); // Apply __currentSchema dynamically

            // builder.Entity<HolidayMaster>()
            //.Property(h => h.Date)
            //.HasConversion(
            //v => v.ToDateTime(TimeOnly.MinValue),
            //v => DateOnly.FromDateTime(v)
            //);


            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder
            // 



            base.OnModelCreating(builder);


        



            builder.Entity<Designation>()
             .HasIndex(d => d.DesignationName)
               .IsUnique();

            builder.Entity<Employee>().ToTable("Employees", __currentSchema);
            builder.Entity<Role>().ToTable("Roles", __currentSchema);
            builder.Entity<EmployeeRole>().ToTable("EmployeeRoles", __currentSchema);
            builder.Entity<EmployeeRole>(entity =>
            {
                entity.HasKey(k => new { k.Email, k.RoleID });

                // Set Email as both Primary Key and Foreign Key to Employee
                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.EmployeeRoles)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email)
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure RoleID as Foreign Key to Role
                entity.HasOne(e => e.Role)
                      .WithMany(r => r.EmployeeRoles)
                      .HasForeignKey(e => e.RoleID);
            });

            builder.Entity<IdentityUserLogin<string>>().ToTable("EmployeeLogins");
            builder.Entity<IdentityUserClaim<string>>().ToTable("EmployeeClaims");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<CompanyGroup>().ToTable("CompanyGroups", __currentSchema);
            builder.Entity<CompanyGroup>(entity =>
            {

                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.CompanyGroups)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email)
                      .OnDelete(DeleteBehavior.Cascade);


            });

            builder.Entity<Company>().ToTable("Companies", __currentSchema);
            builder.Entity<CompanyBranch>().ToTable("CompanyBranches", __currentSchema);
            builder.Entity<CompanyBranchContactDetail>().ToTable("CompanyBranchContactDetailes", __currentSchema);
            builder.Entity<EmployeeBasicDetail>().ToTable("EmployeeBasicDetailes", __currentSchema);
            builder.Entity<EmployeeContactDetail>().ToTable("EmployeeContactDetailes", __currentSchema);
            builder.Entity<EmployeeContactDetail>(entity =>
            {

                // Set Email as  Foreign Key to Employee
                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.EmployeeContactDetailes)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email);


            });

            builder.Entity<AddressDetail>().ToTable("AddressDetailes", __currentSchema);
            builder.Entity<EmployeeContactDetailsFamily>().ToTable("EmployeeFamilyContactDetailes", __currentSchema);
            builder.Entity<EmployeeBankDetail>().ToTable("EmployeeBankDetailes", __currentSchema);
            builder.Entity<EmployeeFamilyDetail>().ToTable("EmployeeFamilyDetailes", __currentSchema);
            builder.Entity<CompanyStatutoryIdentity>().ToTable("CompanyStatutoryIdentities", __currentSchema);
            builder.Entity<Designation>().ToTable("Designations", __currentSchema);
            builder.Entity<EmployeeEducationDetail>().ToTable("EmployeeEducationDetails", __currentSchema);
            builder.Entity<EmployeePersonalDetail>().ToTable("EmployeePersonalDetails", __currentSchema);
            builder.Entity<EmployeeIdentificationProof>().ToTable("EmployeeIdentificationProofs", __currentSchema);
            builder.Entity<EmployeeAttendance>().ToTable("EmployeeAttendances", __currentSchema);
            builder.Entity<EmployeeAttendanceSource>().ToTable("EmployeeAttendanceSources", __currentSchema);
            builder.Entity<PayHead>().ToTable("PayHeads", __currentSchema);
            builder.Entity<PayHeadDetail>().ToTable("PayHeadDetails", __currentSchema);

            builder.Entity<PayHeadTemplate>().ToTable("PayHeadTemplates", __currentSchema);
            builder.Entity<PayHeadTemplateDetail>().ToTable("PayHeadTemplateDetails", __currentSchema);
            builder.Entity<EmployeeMonthlyPay>().ToTable("EmployeeMonthlyPays", __currentSchema);
            builder.Entity<EmployeeStatutoryIdentityNo>().ToTable("EmployeeStatutoryIdentityNos", __currentSchema);
            builder.Entity<CompanyTaxDeductor>().ToTable("CompanyTaxDeductors", __currentSchema);
            builder.Entity<UtilityFinancialYear>().ToTable("UtilityFinancialYears", __currentSchema);
            builder.Entity<ItPreviousEmployment>().ToTable("ItPreviousEmployments", __currentSchema);
            builder.Entity<EmployeeNominee>().ToTable("EmployeeNominees", __currentSchema);
            builder.Entity<EmployeeNomineeType>().ToTable("EmployeeNomineeTypes", __currentSchema);
            builder.Entity<Esirule>().ToTable("Esirules", __currentSchema);
            builder.Entity<Pfrule>().ToTable("Pfrules", __currentSchema);
            builder.Entity<Department>().ToTable("Departments", __currentSchema);
            builder.Entity<Loan>().ToTable("Loans", __currentSchema);
            builder.Entity<EmployeeLoanPayment>().ToTable("EmployeeLoanPayments", __currentSchema);
            builder.Entity<EmployeeLoanRecovery>().ToTable("EmployeeLoanRecoveries", __currentSchema);
            builder.Entity<ItInvestmentSection>().ToTable("ItInvestmentSections", __currentSchema);
            builder.Entity<ItInvestmentOption>().ToTable("ItInvestmentOptions", __currentSchema);
            builder.Entity<ItInvestmentAmount>().ToTable("ItInvestmentAmounts", __currentSchema);
            builder.Entity<ItOtherSourcesOfIncomeHead>().ToTable("ItOtherSourcesOfIncomeHeads", __currentSchema);
            builder.Entity<ItOtherSourcesOfIncomeAmount>().ToTable("ItOtherSourcesOfIncomeAmounts", __currentSchema);
            builder.Entity<LabourWelfare>().ToTable("LabourWelfares", __currentSchema);
            builder.Entity<EmployeeVpfDetail>().ToTable("EmployeeVpfDetails", __currentSchema);
            builder.Entity<EmployeePfDetail>().ToTable("EmployeePfDetails", __currentSchema);
            builder.Entity<ProfessionalTax>().ToTable("ProfessionalTaxes", __currentSchema);
            builder.Entity<ProfessionalTaxSlab>().ToTable("ProfessionalTaxSlabs", __currentSchema);
            builder.Entity<EmployeeCtc>().ToTable("EmployeeCtcs", __currentSchema);
            builder.Entity<EmployeeCtcDetail>().ToTable("EmployeeCtcDetails", __currentSchema);
            builder.Entity<ReimbursementsHead>().ToTable("ReimbursementsHeads", __currentSchema);
            builder.Entity<EmployeeReimbursement>().ToTable("EmployeeReimbursements", __currentSchema);
            builder.Entity<PerquisitesHead>().ToTable("PerquisitesHeads", __currentSchema);
            builder.Entity<EmployeePerquisite>().ToTable("EmployeePerquisites", __currentSchema);
            builder.Entity<ItHouseRent>().ToTable("ItHouseRents", __currentSchema);
            builder.Entity<ItHomeLoanRepayment>().ToTable("ItHomeLoanRepayments", __currentSchema);
            builder.Entity<ItRentalIncome>().ToTable("ItRentalIncomes", __currentSchema);
            builder.Entity<GratuityRule>().ToTable("GratuityRules", __currentSchema);
            builder.Entity<EmployeeGratuity>().ToTable("EmployeeGratuities", __currentSchema);
            builder.Entity<BonusRule>().ToTable("BonusRules", __currentSchema);
            builder.Entity<BonusRule>(entity =>
            {
                entity.Property(e => e.CompanyBranchID);

                entity.HasOne(e => e.CompanyBranch)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyBranchID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.MinimumWagesCategoryId)
                      .IsRequired(false);

                entity.HasOne(e => e.MinimumWagesCategory)
                      .WithMany()
                      .HasForeignKey(e => e.MinimumWagesCategoryId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.Property(e => e.DepartmentId)
                      .IsRequired(false);

                entity.HasOne(e => e.Department)
                      .WithMany()
                      .HasForeignKey(e => e.DepartmentId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.Property(e => e.DesignationId)
                      .IsRequired(false);

                entity.HasOne(e => e.Designation)
                      .WithMany()
                      .HasForeignKey(e => e.DesignationId)
                      .OnDelete(DeleteBehavior.NoAction);

            });

            builder.Entity<LocationType>().ToTable("LocationTypes", __currentSchema);
            builder.Entity<Location>().ToTable("Locations", __currentSchema);
            builder.Entity<MinimumWagesCategory>().ToTable("MinimumWagesCategories", __currentSchema);
            builder.Entity<MinimumWages>().ToTable("MinimumWages", __currentSchema);
            builder.Entity<Currency>().ToTable("Currencies", __currentSchema);
            builder.Entity<PayHeadGroup>().ToTable("PayHeadGroups", __currentSchema);
            builder.Entity<PayHeadGroupMapping>().ToTable("PayHeadGroupMappings", __currentSchema);
            
            // Unique constraint: Same CompanyBranchId cannot have same PayHeadGroupName
            // This is enforced via (PayHeadGroupId, CompanyBranchId) unique index
            // which prevents the same PayHeadGroup from being mapped to the same branch twice
            builder.Entity<PayHeadGroupMapping>()
                .HasIndex(p => new { p.PayHeadGroupId, p.CompanyBranchId })
                .IsUnique();
            builder.Entity<CustomFormula>().ToTable("CustomFormulas", __currentSchema);
            builder.Entity<PayHeadCalculation>().ToTable("PayHeadCalculations", __currentSchema);
            builder.Entity<Salary>().ToTable("Salaries", __currentSchema);
            builder.Entity<Salary>()
                .HasIndex(s => new { s.BranchId, s.Month, s.SalaryYear });
            builder.Entity<PayHeadTemplateMapping>().ToTable("PayHeadTemplateMappings", __currentSchema);
            builder.Entity<SalaryDetail>().ToTable("SalaryDetails", __currentSchema);
            builder.Entity<SalaryLoanRecovery>().ToTable("SalaryLoanRecoveries", __currentSchema);
            builder.Entity<EmployeeLoanDue>().ToTable("EmployeeLoanDues", __currentSchema);
            builder.Entity<MenuMaster>().ToTable("MenuMasters", __currentSchema);
            builder.Entity<MenuMaster>().HasData(Menudata.Menus);
            builder.Entity<Role>().ToTable("Role", __currentSchema);
            builder.Entity<Role>().HasData(Roledata.Roles);
            builder.Entity<MenuRoleMapping>().ToTable("MenuRoleMappings", __currentSchema);
            builder.Entity<MenuRoleMapping>().HasData(MenuRoledata.MenuRoleMappings);

            builder.Entity<PayHeadSlab>().ToTable("PayHeadSlabs", __currentSchema);
            builder.Entity<PayHeadSlabMapping>().ToTable("PayHeadSlabMappings", __currentSchema);
            builder.Entity<SalaryFreezing>().ToTable("SalaryFreezings", __currentSchema);
            builder.Entity<EmployeeFamilyIdentificationProof>().ToTable("EmployeeFamilyIdentificationProofs", __currentSchema);
            builder.Entity<PfPreviousEmployeeDetail>().ToTable("PfPreviousEmployeeDetails", __currentSchema);
            builder.Entity<EmployeeFaceDetail>().ToTable("EmployeeFaceDetails", __currentSchema);
            builder.Entity<AttendenceSource>().ToTable("AttendenceSources", __currentSchema);
            builder.Entity<EmployeeMovement>().ToTable("EmployeeMovements", __currentSchema);
            builder.Entity<ReimburshmentMaster>().ToTable("ReimburshmentMasters", __currentSchema);
            builder.Entity<ReimburshmentLimits>().ToTable("ReimburshmentLimits", __currentSchema);
            builder.Entity<LeaveTypeMaster>().ToTable("LeaveTypeMasters", __currentSchema);


            builder.Entity<ReimbursementRequest>().ToTable("ReimbursementRequests", __currentSchema);
            builder.Entity<ReimbursementRequestStatus>().ToTable("ReimbursementRequestStatuses", __currentSchema);
            builder.Entity<BranchAddressDetail>().ToTable("BranchAddressDetails", __currentSchema);
            builder.Entity<BonusParameter>().ToTable("BonusParameters", __currentSchema);
            builder.Entity<EmployeeEligibiltyDetail>().ToTable("EmployeeEligibiltyDetails", __currentSchema);
            builder.Entity<BonusCalculation>().ToTable("BonusCalculations", __currentSchema);
            builder.Entity<BankMaster>().ToTable("BankMasters", __currentSchema);
            builder.Entity<AnnualComponents>().ToTable("AnnualComponents", __currentSchema);

            builder.Entity<LeaveApply>().ToTable("LeaveApplys", __currentSchema);

            builder.Entity<EmployeeleaveDetail>().ToTable("EmployeeleaveDetails", __currentSchema);


            builder.Entity<EmployeeLoanRequest>().ToTable("EmployeeLoanRequests", __currentSchema);
            builder.Entity<BonusFreezing>().ToTable("BonusFreezings", __currentSchema);
            builder.Entity<ReimburshmentLimitsDesignation>().ToTable("ReimburshmentLimitsDesignation", __currentSchema);
            builder.Entity<BonusDisbursement>().ToTable("BonusDisbursements", __currentSchema);
            builder.Entity<EmployeeBonusDisbursmentDetail>().ToTable("EmployeeBonusDisbursmentDetails", __currentSchema);

            builder.Entity<EmployeeBonusDisbursmentPartAmount>().ToTable("EmployeeBonusDisbursmentPartAmounts", __currentSchema);
            builder.Entity<ArrearMaster>().ToTable("ArrearMasters", __currentSchema);

            builder.Entity<EmployeeArrear>().ToTable("EmployeeArrears", __currentSchema);
            builder.Entity<EmployeeArrearDetail>().ToTable("EmployeeArrearDetails", __currentSchema);

            builder.Entity<Shift>().ToTable("Shifts", __currentSchema);
            builder.Entity<Gratuity>().ToTable("Gratuities", __currentSchema);
            builder.Entity<EmployeeTempBatch>().ToTable("EmployeeTempBatches", __currentSchema);
            builder.Entity<ShiftAllocation>().ToTable("ShiftAllocations", __currentSchema);
            builder.Entity<ShiftChangeAndSwap>().ToTable("ShiftChangeAndSwaps", __currentSchema);
            builder.Entity<BranchOvertimeSetting>().ToTable("BranchOvertimeSettings", __currentSchema);
            builder.Entity<EmployeeAttendanceSetup>().ToTable("EmployeeAttendanceSetups", __currentSchema);
            builder.Entity<OvertimeDailyDetail>().ToTable("OvertimeDailyDetails", __currentSchema);
            builder.Entity<OverTimeMonthlyDetail>().ToTable("OverTimeMonthlyDetails", __currentSchema);
            builder.Entity<OnBoardstatus>().ToTable("OnBoardstatuses", __currentSchema);
            builder.Entity<EmployeeFormStatus>().ToTable("EmployeeFormStatuses", __currentSchema);

            builder.Entity<ExternalApiConfig>().ToTable("ExternalApiConfigs", __currentSchema);
            builder.Entity<SandBoxAPIRequest>().ToTable("SandBoxAPIRequests", __currentSchema);
            builder.Entity<SandBoxAPIResponse>().ToTable("SandBoxAPIResponses", __currentSchema);
            builder.Entity<TenantTDSSubscription>().ToTable("TenantTDSSubscriptions", __currentSchema);
            builder.Entity<HRReview>().ToTable("HRReviews", __currentSchema);
            builder.Entity<AttendencePolicy>().ToTable("AttendencePolicies", __currentSchema);
            builder.Entity<EmployeeAttendencepolicy>().ToTable("EmployeeAttendencepolicies", __currentSchema);

            builder.Entity<InitialSetupStep>().ToTable("InitialSetupSteps", __currentSchema);
            builder.Entity<InitialSetupStatus>().ToTable("InitialSetupStatuses", __currentSchema);
            builder.Entity<BranchLeaveEncashmentSetting>().ToTable("BranchLeaveEncashmentSettings", __currentSchema);
            builder.Entity<LeaveYear>().ToTable("LeaveYears", __currentSchema);
            builder.Entity<EmployeeLeaveEncashment>().ToTable("EmployeeLeaveEncashments", __currentSchema);

            builder.Entity<Language>().ToTable("Languages", __currentSchema);
            builder.Entity<TranslationKey>().ToTable("TranslationKeys", __currentSchema);

            builder.Entity<Translation>().ToTable("Translations", __currentSchema);

            builder.Entity<UserLanguagePreference>().ToTable("UserLanguagePreferences", __currentSchema);

            builder.Entity<Audit_EmployeeCTC>().ToTable("Audit_EmployeeCTCs", __currentSchema);
            builder.Entity<Audit_EmployeeCtcDetail>().ToTable("Audit_EmployeeCtcDetails", __currentSchema);
            builder.Entity<Audit_PayHeadTemplate>().ToTable("Audit_PayHeadTemplates", __currentSchema);
            builder.Entity<Audit_PayHeadTemplateDetail>().ToTable("Audit_PayHeadTemplateDetails", __currentSchema);

            builder.Entity<Audit_Employeepfdetail>().ToTable("Audit_Employeepfdetails", __currentSchema);
            builder.Entity<Audit_Employeevpfdetail>().ToTable("Audit_Employeevpfdetails", __currentSchema);
            builder.Entity<Audit_EmployeeEsiDetail>().ToTable("Audit_EmployeeEsiDetails", __currentSchema);
            builder.Entity<Audit_AttendenceSource>().ToTable("Audit_AttendenceSources", __currentSchema);
            builder.Entity<DataRetentionSetting>().ToTable("DataRetentionSettings", __currentSchema);
            builder.Entity<Hist_EmployeeContactDetailes>().ToTable("Hist_EmployeeContactDetailes", __currentSchema);
            builder.Entity<Hist_EmployeeAttendance>().ToTable("Hist_EmployeeAttendances", __currentSchema);
            builder.Entity<Hist_Employeemovement>().ToTable("Hist_Employeemovements", __currentSchema);
            builder.Entity<Hist_Employeectc>().ToTable("Hist_Employeectcs", __currentSchema);

            builder.Entity<Hist_EmployeeCtcDetail>().ToTable("Hist_EmployeeCtcDetails", __currentSchema);
            builder.Entity<Hist_Salarydetails>().ToTable("Hist_Salarydetails", __currentSchema);
            builder.Entity<Hist_Salary>().ToTable("Hist_Salaries", __currentSchema);




            builder.Entity<ResponsiblityMaster>().ToTable("ResponsiblityMasters", __currentSchema);
            builder.Entity<ResponsiblityArchMapping>().ToTable("ResponsiblityArchMappings", __currentSchema);
            builder.Entity<EmployeeResponsblityMapping>().ToTable("EmployeeResponsblityMappings", __currentSchema);
            builder.Entity<EmployeeResponsblityMapping>(entity =>
            {

                // Set Email as  Foreign Key to Employee
                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.EmployeeResponsblityMappings)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email);


            });
            builder.Entity<TDSStandardDeduction>().ToTable("TDSStandardDeductions", __currentSchema);
            builder.Entity<TDSSlabsSetting>().ToTable("TDSSlabsSettings", __currentSchema);
            builder.Entity<EmployeeTDSHeader>().ToTable("EmployeeTDSHeaders", __currentSchema);
            builder.Entity<EmployeeTDSSchedule>().ToTable("EmployeeTDSSchedules", __currentSchema);
            builder.Entity<ESICalculationMonthLimit>().ToTable("ESICalculationMonthLimits", __currentSchema);









        builder.Entity<BranchWeeklyoff>().ToTable("BranchWeeklyoffs", __currentSchema);
            builder.Entity<ShiftWeeklyoff>().ToTable("ShiftWeeklyoffs", __currentSchema);
            builder.Entity<EmployeeAttendanceDailyDetail>().ToTable("employeeAttendanceDailyDetails", __currentSchema);
            builder.Entity<BranchProbationSetting>().ToTable("BranchProbationSettings", __currentSchema);
            builder.Entity<GroupTenantMapping>().ToTable("GroupTenantMappings", __currentSchema);
            builder.Entity<GroupTenantMapping>(entity =>
            {

                // Set Email as  Foreign Key to Employee
                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.GroupTenantMappings)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email);


            });













            builder.Entity<PFAndESIReport>().HasNoKey().ToView("PFAndESIReport", __currentSchema);
            builder.Entity<EmployeeExtensionReport>().HasNoKey().ToView("EmployeeExtensionReport", __currentSchema);
            builder.Entity<EmployeeReport>().HasNoKey().ToView("EmployeeReport", __currentSchema);//this is for view








            //builder.Entity<MasterLocation>().ToTable("MasterLocations", "dbo");




        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddCreatedByOrUpdatedBy();
            return await base.SaveChangesAsync(true, cancellationToken);
        }

        public override int SaveChanges()
        {
            AddCreatedByOrUpdatedBy();
            return base.SaveChanges();
        }

        private void AddCreatedByOrUpdatedBy()
        {
            ChangeTracker.DetectChanges();

            var processedEntities = new HashSet<object>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is BaseClass && !processedEntities.Contains(entry.Entity))
                {
                    processedEntities.Add(entry.Entity);
                    SetAuditFields(entry, processedEntities);
                }
            }
        }

        private void SetAuditFields(EntityEntry entry, HashSet<object> processedEntities)
        {
            if (entry.Entity is BaseClass baseEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    baseEntity.CreatedDate = DateTime.UtcNow;
                    baseEntity.CreatedBy = _currentUserEmail;
                    baseEntity.ModifiedDate = DateTime.UtcNow;
                    baseEntity.ModifiedBy = _currentUserEmail;
                }
                else if (entry.State == EntityState.Modified)
                {
                    Entry(baseEntity).Property(x => x.CreatedBy).IsModified = false;
                    Entry(baseEntity).Property(x => x.CreatedDate).IsModified = false;
                    baseEntity.ModifiedDate = DateTime.UtcNow;
                    baseEntity.ModifiedBy = _currentUserEmail;
                }

                // Recursively apply audit fields for loaded navigation properties
                foreach (var navigation in entry.Navigations)
                {
                    if (!navigation.IsLoaded) continue;

                    if (navigation.CurrentValue is IEnumerable<object> collection)
                    {
                        foreach (var item in collection)
                        {
                            if (item != null && !processedEntities.Contains(item))
                            {
                                var navEntry = Entry(item);
                                processedEntities.Add(item);
                                SetAuditFields(navEntry, processedEntities);
                            }
                        }
                    }
                    else if (navigation.CurrentValue != null && !processedEntities.Contains(navigation.CurrentValue))
                    {
                        var navEntry = Entry(navigation.CurrentValue);
                        processedEntities.Add(navigation.CurrentValue);
                        SetAuditFields(navEntry, processedEntities);
                    }
                }
            }
        }
    }
}        
    


