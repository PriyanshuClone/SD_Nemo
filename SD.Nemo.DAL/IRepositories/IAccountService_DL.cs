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
        Task<IdentityResult> Register(Employee tblEmployee, string Password, string schema);
        Task<Role> RoleByAdmin(string value, string schema);
        Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole, string schema);

        Task<bool> CreateAndMigrateSchema(string schemaName);
        Task<bool> SynchronizeAllSchemas();

        Task<Employee> getEmployeeByEmailAsync(string email);
        Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email);
        Task<Company?> getCompanyGroupData(string Email);
        Task<CompanyBranch?> getCompanyBranchData(Guid? companyId);
        Task<List<TblRoleForlogin>> getEmployeeRoleandMenuData(string Email);

        Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword);


        Task<Employee> GetUserByEmailAsync(string email);
        Task AddUserAsync(Employee employee);

        Task UpdateUserAsync(Employee user);

        Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password);
        Task<bool> AssignEmployeeRole(string email, string role);
        Task<IdentityResult> EmployeerRegister(Employee tblEmployee, string password);
        Task<IdentityResult> CreateEmployeeAsync(Employee employee, string password);
        Task CreateEmployeeContactAsync(EmployeeContactDetail employeeContactDetail);
        Task<EmployeeContactDetail> CreateEmployeeContact(EmployeeContactDetail employeeContactDetail);

        Task InsertOnboardingStatusAsync(string email, DateTime? invitationDate = null);


        Task<List<OnBoardstatus>> Getbustatus(string status);
        Task<List<OnBoardStatusDto>> GetBusStatuswithName(string status);

        Task<List<OnBoardStatusDto>> GetBusStatusemail(string status);
        Task<(string Email, string FirstName, string TenantSchema)?> GetEmployeeSchemaAsync(string employeeId);

        Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword);

        Task<Guid?> GetEmployeeIdFromTempBatchByEmailAsync(string email, Guid? employeeId = null);

        //Group Tenant ................................x............................................x........................................x............................................x....................................x
        Task<GroupTenantMapping> CreateGroupTenant(GroupTenantMapping GroupTenantMapping);

        List<GroupTenantMapping> GroupTenantList(string email);
        Task<GroupTenantMapping> GroupTenantById(Guid GroupTenantMappingId);


        Task<GroupTenantMapping> GroupTenantUpdate(GroupTenantMapping GroupTenantMapping);

        Task<bool> DeleteGroupTenant(Guid GroupTenantMappingId);
        Task<IdentityResult> GroupTenantRegister(Employee tblEmployee, string password, string schemaName);
        Task<(bool IsUpdated, string Message)> UpdateTenantSchemaAsync(string emailID, string tenantSchema, string companyName);
        Task<(bool IsRemoved, string Message)> RemoveTenantSchemaAsync(string EmailID);
        Task<List<Employee>> GetEmployeesGroupedByTenantAsync();
        Task<int> GetEmployeeCountBySchemaAsync(string schema);
        Task<(string PayStatus, string? PayRunDate)> GetPayStatusBySchemaAsync(string schema);
        Task<Company?> GetCompanyDetailsBySchemaAsync(string schema);
        Task<Employee?> GetEmployeeByEmailAsync(string email);
        Task<List<(string Email, bool HasStarted, string EmployeeId, string TenantSchema, string FirstName)>> GetPendingOnboardingProgressAsync(); // Updated return type
    }
}
