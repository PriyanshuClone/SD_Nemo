using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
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
        Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password);
        Task<bool> AssignEmployeeRole(string email, string role);
    }
}
