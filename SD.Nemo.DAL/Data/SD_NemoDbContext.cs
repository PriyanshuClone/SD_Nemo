using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class SD_NemoDbContext : IdentityDbContext<TblEmployee>
    {
        public SD_NemoDbContext(DbContextOptions<SD_NemoDbContext> options) :base(options)
        {

        }

        public DbSet<TblEmployee> Employees { get; set; }
        public DbSet<IdentityRole> Roles { get; set; }
        public DbSet<IdentityUserRole<string>> EmployeeRoles { get; set; }
        public DbSet<IdentityUserLogin<string>> EmployeeLogins { get; set; }
        public DbSet<IdentityUserClaim<string>> EmployeeClaims { get; set; }
        public DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }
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









        }
        //public override int SaveChanges(bool acceptAllChangesOnSuccess)
        //{
        //    OnBeforeSaving();
        //    return base.SaveChanges(acceptAllChangesOnSuccess);
        //}

        //public override async Task<int> SaveChangesAsync(
        //   bool acceptAllChangesOnSuccess,
        //   CancellationToken cancellationToken = default(CancellationToken)
        //)
        //{
        //    OnBeforeSaving();
        //    return (await base.SaveChangesAsync(acceptAllChangesOnSuccess,
        //                  cancellationToken));
        //}

        //private void OnBeforeSaving()
        //{
        //    var entries = ChangeTracker.Entries();
        //    var utcNow = DateTime.UtcNow;

        //    foreach (var entry in entries)
        //    {
        //        // for entities that inherit from BaseEntity,
        //        // set UpdatedOn / CreatedOn appropriately
        //        if (entry.Entity is BaseEntity trackable)
        //        {
        //            switch (entry.State)
        //            {
        //                case EntityState.Modified:
        //                    // set the updated date to "now"
        //                    trackable.ModifiedDate = utcNow;

        //                    // mark property as "don't touch"
        //                    // we don't want to update on a Modify operation
        //                    entry.Property("CreatedOn").IsModified = false;
        //                    break;

        //                case EntityState.Added:
        //                    // set both updated and created date to "now"
        //                    trackable.CreatedDate = utcNow;
        //                    trackable.ModifiedDate = utcNow;
        //                    break;
        //            }
        //        }
        //    }
        //}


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
        //}

    }

}
