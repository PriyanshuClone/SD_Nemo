using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IAccountService_BL
    {
        Task<RegistrationResponseDto> Register(RegistrationRequestDto userForRegistration);
        Task<LoginResponseDto> Login(LoginRequestDto userForLogin);

        Task<EmployeeLoginResponseDto> EmployeeLoginDetail(string Email);

        Task<ChangePasswordResponseDto> ChangePasswordAsync(string Email, string currentPassword, string newPassword);
        Task<IdentityResult> ResetPasswordAsync(string email, string newPassword); // optional for forgot password
        Task<bool> AssignRole(RoleRequestDto roleRequestDto);

        Task<RegistrationResponseDto> EmployeeRegisterWithContactID(EmployeeRegistrationWithContactRequestDto userForEmployeeRegistrationWithContactRequestDto);

        Task<List<RegistrationResponseDto>> BulkEmployeeRegisterWithContactID(List<EmployeeRegistrationWithContactRequestDto> usersForEmployeeRegistrationWithContactRequestDto);

        Task<Employee> GetOrAddUserAsync(string FirstName, string LastName, string email);

        Task<List<RegistrationResponseDto>> BulkRegister(List<BulkRegistrationRequestDto> employees);
        Task<List<OnBoardstatus>> Getbustatus(string status);
        Task<List<OnBoardStatusDto>> GetBusStatuswithName(string status);
        Task<List<OnBoardStatusDto>> GetBusStatusemail(string status);
        Task<bool> ForgotPasswordAsync(string email);
        Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword);

        //Group Tenant .........................x...................................x..........................................x........................................x..............................x
        Task<RegistrationResponseDto> CreateGroupTenant(GroupTenantMappingDto UserForShiftDto);

        List<GroupTenantMappingDto> GroupTenantList(string email);
        Task<GroupTenantMappingDto> GroupTenantById(Guid GroupTenantMappingId);


        Task<RegistrationResponseDto> GroupTenantUpdate(GroupTenantMappingDto UserForShiftDto);

        Task<bool> DeleteGroupTenant(Guid GroupTenantMappingId);
        Task<RegistrationResponseDto> RegistrationUnderGroupTenant(RegistrationGroupTenantDto userForRegistration);

        Task<(bool IsUpdated, string Message)> UpdateTenantSchemaAsync(string emailID, string tenantSchema, string companyName);
        Task<(bool IsRemoved, string Message)> RemoveTenantSchemaAsync(string EmailId);
        Task<List<EmployeeGroupDto>> GetEmployeesByGroupTenantAsync(string? groupTenantName);
        Task<LoginResponseDto> LoginGroupTenant(LoginGroupTenantDto userForLogin);
        Task<string> BulkResetPasswordAsync(List<string> emails);
        Task<List<string>> SendOnboardingRemindersAsync(string type, string? email = null); // type: "NotStarted" or "Incomplete"
        Task<bool> SendHRRemarkAsync(string email, string remark);
        Task<LoginResponseDto> VerifyTwoFactorAsync(VerifyTwoFactorDto verifyDto);
        Task<bool> UnblockUserAsync(string email);
        Task<List<string>> GetUserRolesAsync(string email);
        Task<bool> SetTwoFactorEnabledAsync(string email, bool enabled);
    }
}

