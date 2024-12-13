using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SD.Nemo.BAL.Service
{
    public class AccountService_BL : IAccountService_BL
    {
        private readonly IAccountService_DL _accountService_DL;
        private readonly IMapper _mapper;
        private readonly JwtOptions _jwtOptions;
        public AccountService_BL(IAccountService_DL accountService_DL, IMapper mapper, IOptions<JwtOptions> jwtOptions)
        {
            _accountService_DL = accountService_DL;
            _mapper = mapper;
            _jwtOptions = jwtOptions.Value;
        }
        public async Task<RegistrationResponseDto> Register(RegistrationRequestDto userForRegistration)
        {
            var employee = _mapper.Map<Employee>(userForRegistration);

            var result = await _accountService_DL.Register(employee, userForRegistration.Password);
            return new RegistrationResponseDto { IsSuccessfulRegistration = result.Succeeded, Errors = result.Errors.Select(e => e.Description) };


        }

        public async Task<LoginResponseDto> Login(LoginRequestDto userForLogin)
        {
            var employee = await _accountService_DL.getEmployeeByEmailAsync(userForLogin.Email);
            var isValid = await _accountService_DL.CheckEmployeePasswordAsync(employee, userForLogin.Password);
            var employeeBasicData = await _accountService_DL.getEmployeeBasicData(employee.Email);


            if (employee != null && isValid)
            {
                var token = GenerateToken(employee);


                EmployeeDto employeeDto = new EmployeeDto
                {
                    Email = employee.Email,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    CompanyName = employeeBasicData?.Company.CompanyName,
                    BranchName = employeeBasicData?.CompanyBranch.CompanyBranchName,
                    EmployeeCode = employeeBasicData?.EmployeeCode
                };

                LoginResponseDto loginResponseDto = new LoginResponseDto
                {
                    Employee = employeeDto,
                    Token = token
                };
                return loginResponseDto;
            }
            else
            {
                LoginResponseDto loginResponseDto = new LoginResponseDto
                {
                    Errors = "Invalid UserName or Password"
                };
                // ModelState.AddModelError("", "Invalid UserName or Password");
                return loginResponseDto;
            }
        }


        private string GenerateToken(Employee employee)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);
            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email , employee.Email),
                new Claim(JwtRegisteredClaimNames.Sub , employee.Id),
                new Claim(JwtRegisteredClaimNames.GivenName , employee.UserName)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = _jwtOptions.Audience,
                Issuer = _jwtOptions.Issuer,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                                                                  SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> AssignRole(RoleRequestDto roleRequestDto)
        {
            return await _accountService_DL.AssignEmployeeRole(roleRequestDto.Email, roleRequestDto.Role);
        }



        public async Task<RegistrationResponseDto> EmployeeRegisterWithContactID(EmployeeRegistrationWithContactRequestDto userForEmployeeRegistrationWithContactRequestDto)
        {
            var employee = _mapper.Map<Employee>(userForEmployeeRegistrationWithContactRequestDto);
            var employeeContactDetail = _mapper.Map<EmployeeContactDetail>(userForEmployeeRegistrationWithContactRequestDto);


            var result = await _accountService_DL.Register(employee, userForEmployeeRegistrationWithContactRequestDto.Password);
            employeeContactDetail.Email = employee.Email;
            var resulte = await _accountService_DL.CreateEmployeeContact(employeeContactDetail);

            return new RegistrationResponseDto { IsSuccessfulRegistration = result.Succeeded, Errors = result.Errors.Select(e => e.Description) };


        }


    }
}

