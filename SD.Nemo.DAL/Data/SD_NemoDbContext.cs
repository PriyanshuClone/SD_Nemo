using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class SD_NemoDbContext : IdentityDbContext<Employee>
    {
        public SD_NemoDbContext(DbContextOptions<SD_NemoDbContext> options) :base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
        public override DbSet<IdentityRole> Roles { get; set; }
        public DbSet<IdentityUserRole<string>> EmployeeRoles { get; set; }
        public DbSet<IdentityUserLogin<string>> EmployeeLogins { get; set; }
        public DbSet<IdentityUserClaim<string>> EmployeeClaims { get; set; }
        public override DbSet<IdentityRoleClaim<string>> RoleClaims { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder
            // 
            builder.Entity<Employee>().ToTable("Employees", "dbo");
            builder.Entity<IdentityRole>().ToTable("Roles", "dbo");
            builder.Entity<IdentityUserRole<string>>().ToTable("EmployeeRoles");
            builder.Entity<IdentityUserLogin<string>>().ToTable("EmployeeLogins");
            builder.Entity<IdentityUserClaim<string>>().ToTable("EmployeeClaims");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
           // builder.Entity<TblEmployeeMonthlyPay>().ToTable("TblEmployeeMonthlyPay", "dbo");
           // builder.Entity<TblEmployeePersonalDetail>().ToTable("TblEmployeePersonalDetail", "dbo");
           // builder.Entity<TblLoan>().ToTable("TblLoan", "dbo");
           
        }
    }
}
