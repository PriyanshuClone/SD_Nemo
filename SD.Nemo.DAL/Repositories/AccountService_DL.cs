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
        public async Task<IdentityResult> Register(Employee tblEmployee, string Password)
        {
           return await _userManager.CreateAsync(tblEmployee, Password);
           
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

        //public async Task<EmployeeBasicDetail> getEmployeeBasicData(string Email)
        //{
        //    return await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Include(E => E.EmployeeContactDetails.Where(x => x.Email == Email));

        //}

        public async Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email)
        {
            var result = await _SD_NemoDbContext.EmployeeBasicDetails
                 .Include(e => e.Company)
                 .Include(e => e.CompanyBranch)
                .Include(e => e.EmployeeContactDetails)
                .FirstOrDefaultAsync(e => e.EmployeeContactDetails.Any(x => x.Email == Email));
            return result;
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
    }
}