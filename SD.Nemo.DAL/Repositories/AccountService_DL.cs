using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class AccountService_DL : IAccountService_DL
    {
        private readonly UserManager<Employee> _userManager;
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountService_DL(UserManager<Employee> userManager, SD_NemoDbContext SD_NemoDbContext,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _SD_NemoDbContext = SD_NemoDbContext;
            _roleManager = roleManager;
        }
        //public async Task<IdentityResult> Register(Employee tblEmployee, string Password)
        //{
        //    return await _userManager.CreateAsync(tblEmployee, Password);

        //}






        public async Task<IdentityResult> Register(Employee tblEmployee, string password, string schemaName)
        {
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                var result = await _userManager.CreateAsync(tblEmployee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                // ✅ Validate the schema name before using it
                if (!Regex.IsMatch(schemaName, @"^[a-zA-Z0-9_]+$"))
                    throw new ArgumentException("Invalid schema name.");

                // Inject validated schema name
                var tableName = $"{schemaName}.Employees";

                var sql = $@"
            INSERT INTO {tableName} 
                (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                 PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
                 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount,TenantSchema)
            VALUES 
                (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
                 @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16,@p17)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema

                );

                await transaction.CommitAsync();
                return result;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<Role> RoleByAdmin( string value , string schema)
        {


            var sql = $"SELECT * FROM [{schema}].[Role] WHERE RoleName = @p0";
            var result = await _SD_NemoDbContext.Roles
                            .FromSqlRaw(sql, value)
                            .FirstOrDefaultAsync();

            return result;
        }

        //public async Task<Role> RoleByAdmin(string value)
        //{
        //    var result = await _SD_NemoDbContext.Roles
        //                .FirstOrDefaultAsync(u => u.RoleName == value);
        //    return result;
        //}




        //public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole)
        //{
        //    var result = await _SD_NemoDbContext.AddAsync(employeeRole);
        //    _SD_NemoDbContext.SaveChanges();
        //    return employeeRole;
        //}


        public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole, string schema)
        {
            // 1. Check if schema exists (using ExecuteScalarAsync extension method recommended earlier)
            var schemaCheckSql = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @p0";
            var schemaExists = await _SD_NemoDbContext.Database.ExecuteScalarAsync<int>(schemaCheckSql, schema);
            if (schemaExists == 0)
                throw new Exception($"Schema '{schema}' does not exist.");

            // 2. Fill system-generated fields
            employeeRole.CreatedDate = DateTime.UtcNow;
            employeeRole.ModifiedDate = DateTime.UtcNow;
            employeeRole.CreatedBy = "System"; // or pass user ID/email from session
            employeeRole.ModifiedBy = "System";

            // 3. Insert using raw SQL
            var sql = $@"
        INSERT INTO [{schema}].[EmployeeRoles]
        ( Email, RoleId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
        VALUES
        (@p0, @p1, @p2, @p3, @p4, @p5);";

            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                employeeRole.Email,
                employeeRole.RoleID,
                employeeRole.CreatedBy,
                employeeRole.CreatedDate,
                employeeRole.ModifiedBy,
                employeeRole.ModifiedDate
            );

            return employeeRole;
        }




        public async Task<EmployeeRole> CreateEmployeeRole( EmployeeRole employeeRole , string schema)
        {
            // 1. Check if schema exists
            var schemaExists = await _SD_NemoDbContext
                .Database.ExecuteSqlRawAsync($@"
            IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @p0)
                SELECT 1
            ELSE
                THROW 50000, 'Schema not found.', 1;",
                    schema);

            // 2. Insert into the correct schema dynamically
            var sql = $@"
             INSERT INTO [{schema}].[EmployeeRole]
             (EmployeeRoleId, EmployeeId, RoleId, AssignedDate)
             VALUES
            (@p0, @p1, @p2, @p3);";

            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                employeeRole.RoleID,
                employeeRole.Email
               
            );

            return employeeRole;
        }







        public async Task<IdentityResult> ChangePasswordAsync(Employee employee, string currentPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(employee, currentPassword, newPassword);
        }





        public async Task<Employee> getEmployeeByEmailAsync(string email)
        {
            return await _userManager
                .FindByEmailAsync(email);

        }
        public async Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password)
        {
            return await _userManager.CheckPasswordAsync(tblEmployee, Password);
        }




        public async Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email)
        {
            var result = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e =>e.EmployeePersonalDetails)
                 .Include(e => e.Company)
                 .Include(e => e.CompanyBranch)
                 .Include(D => D.Department)
                 .Include(d => d.Designation)
                .Include(e => e.EmployeeContactDetails)
                .FirstOrDefaultAsync(e => e.EmployeeContactDetails.Any(x => x.Email == Email));
            return result;
        }


        public async Task<Company?> getCompanyGroupData(string Email)
        {
            var result = await _SD_NemoDbContext.Companies
                .Include(e => e.CompanyGroup)
                // .Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(e => e.CompanyGroup.Email == Email);
            return result;
        }


        public async Task<List<TblRoleForlogin>> getEmployeeRoleandMenuData(string email)
        {
            var menus = await _SD_NemoDbContext.EmployeeRoles
                .Where(er => er.Email == email)
                .SelectMany(er => er.Role.MenuRoleMappings)
                .Select(mrm => new
                {
                    Menu = mrm.MenuMaster,
                    RoleName = mrm.RoleMaster.RoleName,
                    RoleDisplayName = mrm.RoleMaster.RoleDisplayName
                })
                .Select(data => new TblRoleForlogin
                {
                    MenuID = data.Menu.MenuID,
                    MenuName = data.Menu.MenuName,
                    MenuDisplayName = data.Menu.MenuDisplayName,
                    MenuPath = data.Menu.MenuPath,
                    MenuParentId = data.Menu.MenuParentId,
                    RoleName = data.RoleName, // Add RoleName
                    RoleDisplayName = data.RoleDisplayName, // Add RoleDisplayName
                    //MenuParent = data.Menu.MenuParentId != null
                    //    ? new TblRoleForlogin
                    //    {
                    //        MenuID = data.Menu.MenuParent.MenuID,
                    //        MenuName = data.Menu.MenuParent.MenuName,
                    //        MenuDisplayName = data.Menu.MenuParent.MenuDisplayName,
                    //        MenuPath = data.Menu.MenuParent.MenuPath
                    //    }
                    //    : null
                })
                .Distinct()
                .ToListAsync();

            return menus;
        }




        //public async Task<List<MenuMaster>> getEmployeeRoleandMenuData(string email)
        //{
        //    var result = await _SD_NemoDbContext.EmployeeRoles
        //        .Where(er => er.Email == email)
        //        .Include(er => er.Role.MenuRoleMappings) // Include MenuRoleMappings
        //        .ThenInclude(mrm => mrm.MenuMaster)     // Include MenuMaster
        //        .SelectMany(er => er.Role.MenuRoleMappings.Select(mrm => mrm.MenuMaster)) // Flatten menus
        //        .Include(menu => menu.MenuParent)      // Include parent menus if they exist
        //        .Distinct()
        //        .ToListAsync();
        //    return result;
        //}




        public async Task<IdentityResult> EmployeerRegister(Employee tblEmployee, string password)
        {
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                // Primary insert using Identity
                var result = await _userManager.CreateAsync(tblEmployee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                // Secondary insert into Bubna schema using raw SQL
                var sql = @"INSERT INTO Bubna.Employees (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                                                PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
                                                TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount,TenantSchema)
                    VALUES (@p0, @p1, @p2, @p3, @p4, @p5, 
                            @p6, @p7, @p8, @p9, @p10, 
                            @p11, @p12, @p13, @p14 , @p15, @p16,@p17)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema
                );

                await transaction.CommitAsync();
                return result;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw; // or return IdentityResult.Failed(...)
            }
        }




        public async Task<EmployeeContactDetail> CreateEmployeeContact(EmployeeContactDetail employeeContactDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeContactDetail;
        }


        public async Task<bool> AssignEmployeeRole(string email, string role)
        {
            var user = _SD_NemoDbContext.Employees.FirstOrDefault(x => x.Email.ToLower() == email.ToLower());
            if (user != null)
            {
                if (!_roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
                }

                await _userManager.AddToRoleAsync(user, role);

               return  true;
            }
            return false;
        }


    
         public async Task<Employee> GetUserByEmailAsync(string email)
         {
            var result = await _SD_NemoDbContext.Employees.FirstOrDefaultAsync(u => u.Email == email);
            return result;
         }



        public async Task AddUserAsync(Employee employee)
        {
            await _SD_NemoDbContext.Employees.AddAsync(employee);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task UpdateUserAsync(Employee user)
        {
            var existingUser = await _SD_NemoDbContext.Employees
                                  .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser != null)
            {
                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;

                await _SD_NemoDbContext.SaveChangesAsync();
            }
        }


    }
}