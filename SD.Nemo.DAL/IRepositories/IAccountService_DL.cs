using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IAccountService_DL
    {
        Task<IdentityResult> Register(Employee tblEmployee, string Password);

        Task<Employee> getEmployeeByEmailAsync(string email);
        Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email);
        Task<List<TblRoleForlogin>> getEmployeeRoleandMenuData(string Email);
        //  Task<List<MenuMaster>> getEmployeeRoleandMenuData(string Email);

        // Task<List<MenuMaster>> GetMenusByEmailAsync(string email);
        Task<Google_User> GetUserByEmailAsync(string email);
        Task AddUserAsync(Google_User user);

        Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password);
        Task<bool> AssignEmployeeRole(string email, string role);

        Task<EmployeeContactDetail> CreateEmployeeContact(EmployeeContactDetail employeeContactDetail);

    }
}
