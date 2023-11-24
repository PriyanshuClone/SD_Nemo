using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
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
        public DbSet<Company> Companies{ get; set; }
        public DbSet<CompanyBranch> CompanyBranches { get; set; }
        public DbSet<AddressDetail> TblAddressDetailes { get; set; }
        public DbSet<CompanyBranchContactDetail> CompanyBranchContactDetailes { get; set; }
        public DbSet<EmployeeBasicDetail> TblEmployeeBasicDetailes { get; set; }
        public DbSet<EmployeeContactDetail> TblEmployeeContactDetailes { get; set; }
        public DbSet<EmployeeContactDetailsFamily> EmployeeFamilyDetailes { get; set; }
        public DbSet<EmployeeBankDetail> EmployeeBankDetailes { get; set; }
        public DbSet<EmployeeFamilyDetail> EmployeeFamilys { get; set; }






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
            builder.Entity<EmployeeBasicDetail>().ToTable("TblEmployeeBasicDetailes", "dbo");
            builder.Entity<EmployeeContactDetail>().ToTable("TblEmployeeContactDetailes", "dbo");
            builder.Entity<AddressDetail>().ToTable("TblAddressDetailes", "dbo");
            builder.Entity<EmployeeContactDetailsFamily>().ToTable("EmployeeFamilyDetailes", "dbo");
            builder.Entity<EmployeeBankDetail>().ToTable("EmployeeBankDetailes", "dbo");
            builder.Entity<EmployeeFamilyDetail>().ToTable("EmployeeFamilys", "dbo");





        }

    }
}
