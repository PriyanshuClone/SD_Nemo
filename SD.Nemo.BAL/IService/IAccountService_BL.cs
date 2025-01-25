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
        Task<bool> AssignRole(RoleRequestDto roleRequestDto);

        Task<RegistrationResponseDto> EmployeeRegisterWithContactID(EmployeeRegistrationWithContactRequestDto userForEmployeeRegistrationWithContactRequestDto);

        Task<Google_User> GetOrAddUserAsync(string name, string email, string profilePicture);
    }
}

