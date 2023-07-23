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
       Task<IdentityResult> Register(TblEmployee tblEmployee, string Password);

        Task<TblEmployee> getEmployeeByEmailAsync(string email);
        Task<bool> CheckEmployeePasswordAsync(TblEmployee tblEmployee, string Password);
        Task<bool> AssignEmployeeRole(string email, string role);
    }
}
