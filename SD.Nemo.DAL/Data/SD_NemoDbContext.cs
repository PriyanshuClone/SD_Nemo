using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Data
{
    public class SD_NemoDbContext : IdentityDbContext<TblEmployee>
    {
        private string _currentUserEmail;
        public SD_NemoDbContext(DbContextOptions<SD_NemoDbContext> options, IUserResolverService? userService) :base(options)
        {
            _currentUserEmail = !string.IsNullOrEmpty(userService.GetUserEmail()) ? userService.GetUserEmail() : "Anonymous";
        }

        public DbSet<TblEmployee> Employees { get; set; }
        public DbSet<IdentityRole> Roles { get; set; }
        public DbSet<IdentityUserRole<string>> EmployeeRoles { get; set; }
        public DbSet<IdentityUserLogin<string>> EmployeeLogins { get; set; }
        public DbSet<IdentityUserClaim<string>> EmployeeClaims { get; set; }
        public DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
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
        public DbSet<PayHeadDeduction> PayHeadDeductions { get; set; }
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






        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder
            // 
            builder.Entity<TblEmployee>().ToTable("Employees", "dbo");
            builder.Entity<IdentityRole>().ToTable("Roles", "dbo");
            builder.Entity<IdentityUserRole<string>>().ToTable("EmployeeRoles");
            builder.Entity<IdentityUserLogin<string>>().ToTable("EmployeeLogins");
            builder.Entity<IdentityUserClaim<string>>().ToTable("EmployeeClaims");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");

            builder.Entity<Company>().ToTable("Companies", "dbo");
            builder.Entity<CompanyBranch>().ToTable("CompanyBranches", "dbo");
            builder.Entity<CompanyBranchContactDetail>().ToTable("CompanyBranchContactDetailes", "dbo");
            builder.Entity<EmployeeBasicDetail>().ToTable("EmployeeBasicDetailes", "dbo");
            builder.Entity<EmployeeContactDetail>().ToTable("EmployeeContactDetailes", "dbo");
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
            builder.Entity<PayHeadDeduction>().ToTable("PayHeadDeductions", "dbo");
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
            builder.Entity<GratuityRule>().ToTable("GratuityRules", "dbo");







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
