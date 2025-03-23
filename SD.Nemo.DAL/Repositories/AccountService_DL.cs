using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Repositories
{
    public class AccountService_DL : IAccountService_DL
    {
        private readonly UserManager<Employee> _userManager;
        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountService_DL(UserManager<Employee> userManager, ITenantDbContextFactory dbContextFactory,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _dbContextFactory = dbContextFactory;
            _roleManager = roleManager;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<IdentityResult> Register(Employee tblEmployee, string Password)
        {
            using var _SD_NemoDbContext = GetDbContext();
            return await _userManager.CreateAsync(tblEmployee, Password);
           
        }
        public async Task<Role> RoleByAdmin(string value)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.Roles
                        .FirstOrDefaultAsync(u => u.RoleName == value);
            return result;
        }
        public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeRole);
            _SD_NemoDbContext.SaveChanges();
            return employeeRole;
        }
        public async Task<Employee> getEmployeeByEmailAsync(string email)
        {
            using var _SD_NemoDbContext = GetDbContext();
            return await _userManager
                .FindByEmailAsync(email);

        }
        public async Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password)
        {
            using var _SD_NemoDbContext = GetDbContext();
            return await _userManager.CheckPasswordAsync(tblEmployee, Password);
        }

        public async Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email)
        {
            using var _SD_NemoDbContext = GetDbContext();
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

        public async Task<List<TblRoleForlogin>> getEmployeeRoleandMenuData(string email)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
                    RoleDisplayName = data.RoleDisplayName // Add RoleDisplayName               
                })
                .Distinct()
                .ToListAsync();

            return menus;
        }

        public async Task<EmployeeContactDetail> CreateEmployeeContact(EmployeeContactDetail employeeContactDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeContactDetail;
        }
        public async Task<bool> AssignEmployeeRole(string email, string role)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.Employees.FirstOrDefaultAsync(u => u.Email == email);
            return result;
         }
        public async Task AddUserAsync(Employee employee)
        {
            using var _SD_NemoDbContext = GetDbContext();
            await _SD_NemoDbContext.Employees.AddAsync(employee);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(Employee user)
        {
            using var _SD_NemoDbContext = GetDbContext();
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