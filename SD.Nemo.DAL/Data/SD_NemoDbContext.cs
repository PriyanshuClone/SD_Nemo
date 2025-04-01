using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System.Reflection.Emit;

namespace SD.Nemo.DAL.Data
{
    public class SD_NemoDbContext : IdentityDbContext<Employee>
    {
        private string _currentUserEmail;
        public SD_NemoDbContext(DbContextOptions<SD_NemoDbContext> options, IUserResolverService? userService) :base(options)
        {
            _currentUserEmail = !string.IsNullOrEmpty(userService.GetUserEmail()) ? userService.GetUserEmail() : "Anonymous";
        }
        public DbSet<Employee> Employees { get; set; }
        public new DbSet<Role> Roles { get; set; }
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<IdentityUserLogin<string>> EmployeeLogins { get; set; }
        public DbSet<IdentityUserClaim<string>> EmployeeClaims { get; set; }
        public new DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
        public DbSet<CompanyGroup> CompanyGroups { get; set; }
        public DbSet<AttendenceSource> AttendenceSources { get; set; }
        public DbSet<Company> Companies{ get; set; }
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
        public DbSet<PayHeadTemplateMapping> PayHeadTemplateMappings { get; set; }
        public DbSet<SalaryDetail> SalaryDetails { get; set; }
        public DbSet<SalaryLoanRecovery> SalaryLoanRecoveries { get; set; }
        public DbSet<EmployeeLoanDue> EmployeeLoanDues { get; set; }
        public DbSet<MenuMaster> MenuMasters { get; set; }
       // public DbSet<Role> RoleMasters { get; set; }
        public DbSet<MenuRoleMapping> MenuRoleMappings { get; set; }
        public DbSet<PayHeadSlab> PayHeadSlabs { get; set; }
        public DbSet<PayHeadSlabMapping> PayHeadSlabMappings { get; set; }
        public DbSet<SalaryFreezing> SalaryFreezings { get; set; }
        public DbSet<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationProofs { get; set; }
        public DbSet<PfPreviousEmployeeDetail> PfPreviousEmployeeDetails { get; set; }

        public DbSet<PFAndESIReport> PFAndESIReport { get; set; }

        public DbSet<EmployeeExtensionReport> EmployeeExtensionReport { get; set; }
        public DbSet<EmployeeReport> EmployeeReports { get; set; } // This will be mapped to the view

        public DbSet<EmployeeEsiDetail> EmployeeEsiDetails { get; set; }
        public DbSet<EmployeeCtc> EmployeeCtcs { get; set; }
        public DbSet<EmployeeCtcDetail> EmployeeCtcDetails { get; set; }
        public DbSet<LeavesType> LeavesTypes { get; set; }
        public DbSet<LeavesPolicy> LeavesPolicies { get; set; }
        public DbSet<EmployeeAllowedLeaves> EmployeeAllowedLeaves { get; set; }
        public DbSet<EmployeeLeavesTaken> EmployeeLeavesTakens { get; set; }
        public DbSet<ReimbursementsHead> ReimbursementsHeads { get; set; }
        public DbSet<EmployeeReimbursement> EmployeeReimbursements { get; set; }
        public DbSet<PerquisitesHead> PerquisitesHeads { get; set; }
        public DbSet<EmployeePerquisite> EmployeePerquisites { get; set; }
        public DbSet<ItHouseRent> ItHouseRents { get; set; }
        public DbSet<ItHomeLoanRepayment> ItHomeLoanRepayments { get; set; }
        public DbSet<ItRentalIncome> ItRentalIncomes { get; set; }
        public DbSet<EmployeeMovement> EmployeeMovements { get; set; }  
        public DbSet<HolidayMaster>HolidayMasters { get; set; } 
        public DbSet<AttendanceRegularizationRequest> AttendanceRegularizationRequests { get; set; }
        public DbSet<RegularizationTypeMaster> RegularizationTypeMasters { get; set; }
        public DbSet<ReimburshmentMaster> ReimburshmentMasters { get; set; }
        public DbSet<ReimburshmentLimits> ReimburshmentLimits { get; set; }

        public DbSet<TblAttendenceModuleSetup> AttendenceModuleSetups { get; set; }
        public DbSet<Weeklyoff> Weeklyoffs { get; set; }
        public DbSet<TblLeaveTypeMaster> LeaveTypeMasters { get; set; }
        public DbSet<TblLeaveSettingMaster> LeaveSettingMasters { get; set; }
        public DbSet<ReimbursementRequest> ReimbursementRequests { get; set; }
        public DbSet<ReimbursementRequestStatus> ReimbursementRequestStatuses { get; set; }

        public DbSet<LeaveRequestStatus> LeaveRequestStatuses { get; set; }
        public DbSet<BranchAddressDetail> BranchAddressDetails { get; set; }
        public DbSet<BonusParameter> BonusParameters { get; set; }
        public DbSet<BonusRuleRate> BonusRuleRates { get; set; }
        public DbSet<EmployeeEligibiltyDetail> EmployeeEligibiltyDetails { get; set; }
        public DbSet<BonusCalculation> BonusCalculations { get; set; }

        public DbSet<BankMaster> BankMasters { get; set; }
        public DbSet<CompanySettings> CompanySetting { get; set; }

        public DbSet<LeaveApply> LeaveApplys { get; set; }













        protected override void OnModelCreating(ModelBuilder builder)
        {

           // builder.Entity<HolidayMaster>()
           //.Property(h => h.Date)
           //.HasConversion(
           //v => v.ToDateTime(TimeOnly.MinValue),
           //v => DateOnly.FromDateTime(v)
           //);

       



            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder
            // 
            builder.Entity<Employee>().ToTable("Employees", "dbo");
            builder.Entity<Role>().ToTable("Roles", "dbo");
            builder.Entity<EmployeeRole>().ToTable("EmployeeRoles");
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

            builder.Entity<CompanyGroup>().ToTable("CompanyGroups", "dbo");

            builder.Entity<Company>().ToTable("Companies", "dbo");
            builder.Entity<CompanyBranch>().ToTable("CompanyBranches", "dbo");
            builder.Entity<CompanyBranchContactDetail>().ToTable("CompanyBranchContactDetailes", "dbo");
            builder.Entity<EmployeeBasicDetail>().ToTable("EmployeeBasicDetailes", "dbo");
            builder.Entity<EmployeeContactDetail>().ToTable("EmployeeContactDetailes", "dbo");
            builder.Entity<EmployeeContactDetail>(entity =>
            {

                // Set Email as  Foreign Key to Employee
                entity.HasOne(e => e.Employee)
                      .WithMany(e => e.EmployeeContactDetailes)
                      .HasForeignKey(e => e.Email)
                      .HasPrincipalKey(e => e.Email);

               
            });


            builder.Entity<AddressDetail>().ToTable("AddressDetailes", "dbo");
            builder.Entity<EmployeeContactDetailsFamily>().ToTable("EmployeeFamilyContactDetailes", "dbo");
            builder.Entity<EmployeeBankDetail>().ToTable("EmployeeBankDetailes", "dbo");
            builder.Entity<EmployeeFamilyDetail>().ToTable("EmployeeFamilyDetailes", "dbo");
            builder.Entity<CompanyStatutoryIdentity>().ToTable("CompanyStatutoryIdentities", "dbo");
            builder.Entity<Designation>().ToTable("Designations", "dbo");
            builder.Entity<EmployeeEducationDetail>().ToTable("EmployeeEducationDetails", "dbo");
            builder.Entity<EmployeePersonalDetail>().ToTable("EmployeePersonalDetails", "dbo");
            builder.Entity<EmployeeIdentificationProof>().ToTable("EmployeeIdentificationProofs", "dbo");
            builder.Entity<EmployeeAttendance>().ToTable("EmployeeAttendances", "dbo");
            builder.Entity<PayHead>().ToTable("PayHeads", "dbo");
            builder.Entity<PayHeadDetail>().ToTable("PayHeadDetails", "dbo");

            builder.Entity<PayHeadTemplate>().ToTable("PayHeadTemplates", "dbo");
            builder.Entity<PayHeadTemplateDetail>().ToTable("PayHeadTemplateDetails", "dbo");
            builder.Entity<EmployeeMonthlyPay>().ToTable("EmployeeMonthlyPays", "dbo");
            builder.Entity<EmployeeStatutoryIdentityNo>().ToTable("EmployeeStatutoryIdentityNos", "dbo");
            builder.Entity<CompanyTaxDeductor>().ToTable("CompanyTaxDeductors", "dbo");
            builder.Entity<UtilityFinancialYear>().ToTable("UtilityFinancialYears", "dbo");
            builder.Entity<ItPreviousEmployment>().ToTable("ItPreviousEmployments", "dbo");
            builder.Entity<EmployeeNominee>().ToTable("EmployeeNominees", "dbo");
            builder.Entity<EmployeeNomineeType>().ToTable("EmployeeNomineeTypes", "dbo");
            builder.Entity<Esirule>().ToTable("Esirules", "dbo");
            builder.Entity<Pfrule>().ToTable("Pfrules", "dbo");
            builder.Entity<Department>().ToTable("Departments", "dbo");
            builder.Entity<Loan>().ToTable("Loans", "dbo");
            builder.Entity<EmployeeLoanPayment>().ToTable("EmployeeLoanPayments", "dbo");
            builder.Entity<EmployeeLoanRecovery>().ToTable("EmployeeLoanRecoveries", "dbo");
            builder.Entity<ItInvestmentSection>().ToTable("ItInvestmentSections", "dbo");
            builder.Entity<ItInvestmentOption>().ToTable("ItInvestmentOptions", "dbo");
            builder.Entity<ItInvestmentAmount>().ToTable("ItInvestmentAmounts", "dbo");
            builder.Entity<ItOtherSourcesOfIncomeHead>().ToTable("ItOtherSourcesOfIncomeHeads", "dbo");
            builder.Entity<ItOtherSourcesOfIncomeAmount>().ToTable("ItOtherSourcesOfIncomeAmounts", "dbo");
            builder.Entity<LabourWelfare>().ToTable("LabourWelfares", "dbo");
            builder.Entity<EmployeeVpfDetail>().ToTable("EmployeeVpfDetails", "dbo");
            builder.Entity<EmployeePfDetail>().ToTable("EmployeePfDetails", "dbo");
            builder.Entity<ProfessionalTax>().ToTable("ProfessionalTaxes", "dbo");
            builder.Entity<ProfessionalTaxSlab>().ToTable("ProfessionalTaxSlabs", "dbo");
            builder.Entity<EmployeeCtc>().ToTable("EmployeeCtcs", "dbo");
            builder.Entity<EmployeeCtcDetail>().ToTable("EmployeeCtcDetails", "dbo");
            builder.Entity<LeavesType>().ToTable("LeavesTypes", "dbo");
            builder.Entity<LeavesPolicy>().ToTable("LeavesPolicies", "dbo");
            builder.Entity<EmployeeAllowedLeaves>().ToTable("EmployeeAllowedLeaves", "dbo");
            builder.Entity<EmployeeLeavesTaken>().ToTable("EmployeeLeavesTakens", "dbo");
            builder.Entity<ReimbursementsHead>().ToTable("ReimbursementsHeads", "dbo");
            builder.Entity<EmployeeReimbursement>().ToTable("EmployeeReimbursements", "dbo");
            builder.Entity<PerquisitesHead>().ToTable("PerquisitesHeads", "dbo");
            builder.Entity<EmployeePerquisite>().ToTable("EmployeePerquisites", "dbo");
            builder.Entity<ItHouseRent>().ToTable("ItHouseRents", "dbo");
            builder.Entity<ItHomeLoanRepayment>().ToTable("ItHomeLoanRepayments", "dbo");
            builder.Entity<ItRentalIncome>().ToTable("ItRentalIncomes", "dbo");
            builder.Entity<GratuityRule>().ToTable("GratuityRules", "dbo");
            builder.Entity<EmployeeGratuity>().ToTable("EmployeeGratuities", "dbo");
            builder.Entity<BonusRule>().ToTable("BonusRules", "dbo");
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



            builder.Entity<LocationType>().ToTable("LocationTypes", "dbo");
            builder.Entity<Location>().ToTable("Locations", "dbo");
            builder.Entity<MinimumWagesCategory>().ToTable("MinimumWagesCategories", "dbo");
            builder.Entity<MinimumWages>().ToTable("MinimumWages", "dbo");
            builder.Entity<Currency>().ToTable("Currencies", "dbo");
            builder.Entity<PayHeadGroup>().ToTable("PayHeadGroups", "dbo");
            builder.Entity<PayHeadGroupMapping>().ToTable("PayHeadGroupMappings", "dbo");
            builder.Entity<CustomFormula>().ToTable("CustomFormulas", "dbo");
            builder.Entity<PayHeadCalculation>().ToTable("PayHeadCalculations", "dbo");
            builder.Entity<Salary>().ToTable("Salaries", "dbo");
            builder.Entity<PayHeadTemplateMapping>().ToTable("PayHeadTemplateMappings", "dbo");
            builder.Entity<SalaryDetail>().ToTable("SalaryDetails", "dbo");
            builder.Entity<SalaryLoanRecovery>().ToTable("SalaryLoanRecoveries", "dbo");
            builder.Entity<EmployeeLoanDue>().ToTable("EmployeeLoanDues", "dbo");
            builder.Entity<MenuMaster>().ToTable("MenuMasters", "dbo");
            builder.Entity<MenuMaster>().HasData(Menudata.Menus);

            builder.Entity<Role>().ToTable("Role", "dbo");
            builder.Entity<Role>().HasData(Roledata.Roles);


            builder.Entity<MenuRoleMapping>().ToTable("MenuRoleMappings", "dbo");
            builder.Entity<MenuRoleMapping>().HasData(MenuRoledata.MenuRoleMappings);

            builder.Entity<PayHeadSlab>().ToTable("PayHeadSlabs", "dbo");
            builder.Entity<PayHeadSlabMapping>().ToTable("PayHeadSlabMappings", "dbo");
            builder.Entity<SalaryFreezing>().ToTable("SalaryFreezings", "dbo");
            builder.Entity<EmployeeFamilyIdentificationProof>().ToTable("EmployeeFamilyIdentificationProofs", "dbo");
            builder.Entity<PfPreviousEmployeeDetail>().ToTable("PfPreviousEmployeeDetails", "dbo");
            builder.Entity<AttendenceSource>().ToTable("AttendenceSources", "dbo");
            builder.Entity<EmployeeMovement>().ToTable("EmployeeMovements", "dbo");
            builder.Entity<ReimburshmentMaster>().ToTable("ReimburshmentMasters", "dbo");
            builder.Entity<ReimburshmentLimits>().ToTable("ReimburshmentLimits", "dbo");
            builder.Entity<TblAttendenceModuleSetup>().ToTable("AttendenceModuleSetups", "dbo");
            builder.Entity<Weeklyoff>().ToTable("Weeklyoffs", "dbo");
            builder.Entity<TblLeaveTypeMaster>().ToTable("LeaveTypeMasters", "dbo");
            builder.Entity<TblLeaveSettingMaster>().ToTable("LeaveSettingMasters", "dbo");
         

            builder.Entity<ReimbursementRequest>().ToTable("ReimbursementRequests", "dbo");
            builder.Entity<ReimbursementRequestStatus>().ToTable("ReimbursementRequestStatuses", "dbo");
            builder.Entity<LeaveRequestStatus>().ToTable("LeaveRequestStatuses", "dbo");
            builder.Entity<BranchAddressDetail>().ToTable("BranchAddressDetails", "dbo");
            builder.Entity<BonusParameter>().ToTable("BonusParameters", "dbo");
            builder.Entity<BonusRuleRate>().ToTable("BonusRuleRates", "dbo");
            builder.Entity<EmployeeEligibiltyDetail>().ToTable("EmployeeEligibiltyDetails", "dbo");
            builder.Entity<BonusCalculation>().ToTable("BonusCalculations", "dbo");
            builder.Entity<BankMaster>().ToTable("BankMasters", "dbo");

            builder.Entity<LeaveApply>().ToTable("LeaveApplys", "dbo");



















            builder.Entity<PFAndESIReport>().HasNoKey().ToView("PFAndESIReport", "dbo");
            builder.Entity<EmployeeExtensionReport>().HasNoKey().ToView("EmployeeExtensionReport", "dbo");
            builder.Entity<EmployeeReport>().HasNoKey().ToView("EmployeeReport", "dbo");//this is for view



           




            //builder.Entity<MasterLocation>().ToTable("MasterLocations", "dbo");




        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            AddCreatedByOrUpdatedBy();
            return await base.SaveChangesAsync(true, cancellationToken);
        }

        public override int SaveChanges()
        {
            AddCreatedByOrUpdatedBy();
            return base.SaveChanges();
        }


        public void AddCreatedByOrUpdatedBy()
        {
            var entities = ChangeTracker.Entries().Where(x => x.Entity is BaseClass && (x.State == EntityState.Added || x.State == EntityState.Modified));
            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Added)
                {
                    ((BaseClass)entity.Entity).CreatedDate = DateTime.Now;
                    ((BaseClass)entity.Entity).CreatedBy = _currentUserEmail;
                    ((BaseClass)entity.Entity).ModifiedDate = DateTime.Now;
                    ((BaseClass)entity.Entity).ModifiedBy = _currentUserEmail;
                    break;
                }
                else if (entity.State == EntityState.Modified)
                {
                    Entry((BaseClass)entity.Entity).Property(x => x.CreatedBy).IsModified = false;
                    Entry((BaseClass)entity.Entity).Property(y => y.CreatedDate).IsModified = false;
                    ((BaseClass)entity.Entity).ModifiedDate = DateTime.Now;
                    ((BaseClass)entity.Entity).ModifiedBy = _currentUserEmail;
                    break;
                }

            }
        }

    }
}











    //    public void AddCreatedByOrUpdatedBy()
    //    {

    //        var entities = ChangeTracker.Entries().Where(x => x.Entity is BaseClass && (x.State == EntityState.Added || x.State == EntityState.Modified));
    //        foreach (var entity in entities)
    //        {
    //            if (entity.State == EntityState.Added)
    //            {
    //                ((BaseClass)entity.Entity).CreatedDate = DateTime.Now;
    //                //((BaseClass)entity.Entity).CreatedBy = _currentUserEmail;
    //                ((BaseClass)entity.Entity).ModifiedDate = DateTime.Now;
    //                //((BaseClass)entity.Entity).ModifiedBy = _currentUserEmail;
    //                break;
    //            }
    //            else if (entity.State == EntityState.Modified)
    //            {
    //                //Entry((BaseClass)entity.Entity).Property(x => x.CreatedBy).IsModified = false;
    //                Entry((BaseClass)entity.Entity).Property(y => y.CreatedDate).IsModified = false;
    //                ((BaseClass)entity.Entity).ModifiedDate = DateTime.Now;
    //            }
    //                       //((BaseClass)entity.Entity).ModifiedDate = DateTime.Now;
    //            //((BaseEntity)entity.Entity).ModifiedBy = currentUsername;
    //        }
    //        //return base.SaveChanges();
    //    }

    //    }
    ////public override int SaveChanges(bool acceptAllChangesOnSuccess)
    ////{
    ////    OnBeforeSaving();
    ////    return base.SaveChanges(acceptAllChangesOnSuccess);
    ////}

    ////public override async Task<int> SaveChangesAsync(
    ////   bool acceptAllChangesOnSuccess,
    ////   CancellationToken cancellationToken = default(CancellationToken)
    ////)
    ////{
    ////    OnBeforeSaving();
    ////    return (await base.SaveChangesAsync(acceptAllChangesOnSuccess,
    ////                  cancellationToken));
    ////}
    ////        ((BaseClass)entity.Entity).ModifiedBy = _currentUserEmail;
    ////        break;
    ////    }

    ////}

    ////private void OnBeforeSaving()
    ////{
    ////    var entries = ChangeTracker.Entries();
    ////    var utcNow = DateTime.UtcNow;

    ////    foreach (var entry in entries)
    ////    {
    ////        // for entities that inherit from BaseEntity,
    ////        // set UpdatedOn / CreatedOn appropriately
    ////        if (entry.Entity is BaseEntity trackable)
    ////        {
    ////            switch (entry.State)
    ////            {
    ////                case EntityState.Modified:
    ////                    // set the updated date to "now"
    ////                    trackable.ModifiedDate = utcNow;

    ////                    // mark property as "don't touch"
    ////                    // we don't want to update on a Modify operation
    ////                    entry.Property("CreatedOn").IsModified = false;
    ////                    break;

    ////                case EntityState.Added:
    ////                    // set both updated and created date to "now"
    ////                    trackable.CreatedDate = utcNow;
    ////                    trackable.ModifiedDate = utcNow;
    ////                    break;
    ////            }
    ////        }
    ////    }
    ////}


    //public override int SaveChanges()
    //{
    //    var entities = ChangeTracker.Entries().Where(x => x.Entity is BaseEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));
    //    var currentUsername = HttpContext.Connection.RemoteIpAddress != null && HttpContext.Current.User != null
    //        ? HttpContext.Current.User.Identity.Name
    //        : "Anonymous";
    //    foreach (var entity in entities)
    //    {
    //        if (entity.State == EntityState.Added)
    //        {
    //            ((BaseEntity)entity.Entity).CreatedDate = DateTime.Now;
    //            ((BaseEntity)entity.Entity).CreatedBy = currentUsername;
    //        }
    //        else if (entity.State == EntityState.Modified)
    //        {
    //            ((BaseEntity)entity.Entity).ModifiedDate = DateTime.Now;
    //            ((BaseEntity)entity.Entity).ModifiedBy = currentUsername;
    //        }

    //    }
    //    return base.SaveChanges();
        
    


