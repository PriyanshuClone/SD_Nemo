using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Web;

namespace SD.Nemo.BAL.Service
{
    public class AccountService_BL : IAccountService_BL
    {
        private readonly IAccountService_DL _accountService_DL;
        private readonly IMapper _mapper;
        private readonly UserManager<Employee> _userManager;
        private readonly JwtOptions _jwtOptions;
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly IOtpService_BL _otpService;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public AccountService_BL(IAccountService_DL accountService_DL, IMapper mapper, IConfiguration configuration,
            UserManager<Employee> userManager, IOptions<JwtOptions> jwtOptions, IOtpService_BL otpService, 
            SD_NemoDbContext sD_NemoDbContext, IServiceScopeFactory serviceScopeFactory)
        {
            _accountService_DL = accountService_DL;
            _mapper = mapper;
            _configuration = configuration;
            _userManager = userManager;
            _jwtOptions = jwtOptions.Value;
            _otpService = otpService;
            _SD_NemoDbContext = sD_NemoDbContext;
            _serviceScopeFactory = serviceScopeFactory;
        }
        public async Task<RegistrationResponseDto> Register(RegistrationRequestDto userForRegistration)
        {
            var employee = _mapper.Map<Employee>(userForRegistration);
            var schemaName = employee.TenantSchema;

            // Add prefix to avoid conflicts
            //schemaName = $"tenant_{schemaName}";

            var result = await _accountService_DL.Register(employee, userForRegistration.Password, schemaName);

            var Role = await _accountService_DL.RoleByAdmin("Admin", schemaName);

            if (Role != null)
            {

                var employeeRoleDto = new EmployeeRoleDto
                {
                    Email = employee.Email,
                    RoleID = Role.RoleID,

                };

                var employeeRole = _mapper.Map<EmployeeRole>(employeeRoleDto);
                await _accountService_DL.CreateEmployeeRole(employeeRole, schemaName);
            }

            return new RegistrationResponseDto { IsSuccessfulRegistration = result.Succeeded, Errors = result.Errors.Select(e => e.Description) };


        }

        //public async Task<LoginResponseDto> Login(LoginRequestDto userForLogin)
        //{
        //    var employee = await _accountService_DL.getEmployeeByEmailAsync(userForLogin.Email);
        //    var isValid = await _accountService_DL.CheckEmployeePasswordAsync(employee, userForLogin.Password);
        //    var employeeBasicData = await _accountService_DL.getEmployeeBasicData(employee.Email);
        //    var employeeRoleData = await _accountService_DL.getEmployeeRoleandMenuData(employee.Email);



        //    if (employee != null && isValid)
        //    {
        //        var token = GenerateToken(employee);


        //        EmployeeDto employeeDto = new EmployeeDto
        //        {
        //            Email = employee.Email,
        //            FirstName = employee.FirstName,
        //            LastName = employee.LastName,
        //            EmployeId = employeeBasicData?.EmployeeId,
        //            EmployeePhoto = employeeBasicData?.EmployeePersonalDetails?.SingleOrDefault()?.EmployeePhoto,
        //            CompanyName = employeeBasicData?.Company.CompanyName,
        //            CompanyId = employeeBasicData?.Company.CompanyId,
        //            BranchName = employeeBasicData?.CompanyBranch.CompanyBranchName,
        //            BranchID = employeeBasicData?.CompanyBranch.Id,
        //            EmployeeCode = employeeBasicData?.EmployeeCode,
        //            DepartmentName = employeeBasicData?.Department.DepartmentName,
        //            DesignationName = employeeBasicData?.Designation.DesignationName


        //        };

        //        var employeeRoleLoginDtoList = employeeRoleData.Select(roleData => new EmployeeRoleLoginDto
        //        {
        //            MenuID = roleData.MenuID,
        //            MenuName = roleData.MenuName,
        //            MenuDisplayName = roleData.MenuDisplayName,
        //            MenuPath = roleData.MenuPath,
        //            MenuParentId = roleData.MenuParentId,
        //            RoleName = roleData.RoleName,
        //            RoleDisplayName = roleData.RoleDisplayName,

        //        }).ToList();



        //        LoginResponseDto loginResponseDto = new LoginResponseDto
        //        {
        //            Employee = employeeDto,
        //           employeeRoleLoginDtos = employeeRoleLoginDtoList,
        //            Token = token
        //        };
        //        return loginResponseDto;
        //    }
        //    else
        //    {
        //        LoginResponseDto loginResponseDto = new LoginResponseDto
        //        {
        //            Errors = "Invalid UserName or Password"
        //        };
        //        // ModelState.AddModelError("", "Invalid UserName or Password");
        //        return loginResponseDto;
        //    }
        //}

        // Important Alogrithem To Exicute ---------------x----------------------------------------x------------------------------------------x------------------x

        //public async Task<LoginResponseDto> Login(LoginRequestDto userForLogin)
        //{
        //    var employee = await _accountService_DL.getEmployeeByEmailAsync(userForLogin.Email);
        //    if (employee == null)
        //    {
        //        return new LoginResponseDto
        //        {
        //            Errors = "Invalid Username or Password"
        //        };
        //    }

        //    var isValid = await _accountService_DL.CheckEmployeePasswordAsync(employee, userForLogin.Password);
        //    if (!isValid)
        //    {
        //        return new LoginResponseDto
        //        {
        //            Errors = "Invalid Username or Password"
        //        };
        //    }

        //    // Safe to continue
        //    var employeeRoleData = await _accountService_DL.getEmployeeRoleandMenuData(employee.Email);
        //    var employeeBasicData = await _accountService_DL.getEmployeeBasicData(employee.Email);

        //    if(employeeBasicData == null)
        //    {
        //        var CompanyGroupData = await _accountService_DL.getCompanyGroupData(employee.Email);

        //    }

        //    var token = GenerateToken(employee);

        //    EmployeeDto employeeDto = new EmployeeDto
        //    {
        //        Email = employee.Email,
        //        FirstName = employee.FirstName,
        //        LastName = employee.LastName,
        //        EmployeId = employeeBasicData?.EmployeeId ,
        //        EmployeePhoto = employeeBasicData?.EmployeePersonalDetails?.SingleOrDefault()?.EmployeePhoto,
        //        CompanyName = employeeBasicData?.Company?.CompanyName,
        //        CompanyId = employeeBasicData?.Company?.CompanyId,
        //        BranchName = employeeBasicData?.CompanyBranch?.CompanyBranchName,
        //        BranchID = employeeBasicData?.CompanyBranch?.Id,
        //        EmployeeCode = employeeBasicData?.EmployeeCode,
        //        DepartmentName = employeeBasicData?.Department?.DepartmentName,
        //        DesignationName = employeeBasicData?.Designation?.DesignationName
        //    };




        //    var employeeRoleLoginDtoList = employeeRoleData?
        //        .Select(roleData => new EmployeeRoleLoginDto
        //        {
        //            MenuID = roleData.MenuID,
        //            MenuName = roleData.MenuName,
        //            MenuDisplayName = roleData.MenuDisplayName,
        //            MenuPath = roleData.MenuPath,
        //            MenuParentId = roleData.MenuParentId,
        //            RoleName = roleData.RoleName,
        //            RoleDisplayName = roleData.RoleDisplayName,
        //        }).ToList() ?? new List<EmployeeRoleLoginDto>();

        //    return new LoginResponseDto
        //    {
        //        Employee = employeeDto,
        //        employeeRoleLoginDtos = employeeRoleLoginDtoList,
        //        Token = token
        //    };
        //}






        public async Task<LoginResponseDto> Login(LoginRequestDto userForLogin)
        {
            var employee = await _userManager.FindByEmailAsync(userForLogin.Email);
            if (employee == null)
            {
                return new LoginResponseDto { Errors = "Invalid email or password" };
            }

            if (await _userManager.IsLockedOutAsync(employee))
            {
                return new LoginResponseDto { IsLockedOut = true, Errors = "Account is blocked. Please reset password or ask admin to unblock." };
            }

            var isValid = await _userManager.CheckPasswordAsync(employee, userForLogin.Password);
            if (!isValid)
            {
                await _userManager.AccessFailedAsync(employee);
                if (await _userManager.IsLockedOutAsync(employee))
                {
                    return new LoginResponseDto { IsLockedOut = true, Errors = "Too many failed attempts. Your account is now blocked." };
                }
                return new LoginResponseDto { Errors = "Invalid email or password" };
            }

            await _userManager.ResetAccessFailedCountAsync(employee);

            if (employee.TwoFactorEnabled)
            {
                var code = await _userManager.GenerateTwoFactorTokenAsync(employee, TokenOptions.DefaultEmailProvider);
                await _otpService.SendGenericEmailAsync(employee.Email, "Your 2FA Verification Code", $@"
                    <html>
                    <body>
                        <h3>Security Verification</h3>
                        <p>Your 2FA verification code is: <strong>{code}</strong></p>
                        <p>This code will expire in 10 minutes.</p>
                    </body>
                    </html>");
                return new LoginResponseDto { RequiresTwoFactor = true };
            }

            // var employeeRoleData = await _accountService_DL.getEmployeeRoleandMenuData(employee.Email);
            // var employeeBasicData = await _accountService_DL.getEmployeeBasicData(employee.Email);

            //string? TenantSchema = null;

            //string? companyName = null;
            //Guid? companyId = null;
            //string? branchName = null;
            //Guid? branchId = null;

            //Guid? employeeId = null;
            //string? employeePhoto = null;
            //string? employeeCode = null;
            //string? departmentName = null;
            //string? designationName = null;

            //if (employeeBasicData != null)
            //{
            //    companyName = employeeBasicData.Company?.CompanyName;
            //    companyId = employeeBasicData.Company?.CompanyId;
            //    branchName = employeeBasicData.CompanyBranch?.CompanyBranchName;
            //    branchId = employeeBasicData.CompanyBranch?.Id;
            //    employeeId = employeeBasicData.EmployeeId;
            //    employeePhoto = employeeBasicData.EmployeePersonalDetails?.SingleOrDefault()?.EmployeePhoto;
            //    employeeCode = employeeBasicData.EmployeeCode;
            //    departmentName = employeeBasicData.Department?.DepartmentName;
            //    designationName = employeeBasicData.Designation?.DesignationName;
            //}
            //else
            //{
            //    var companyGroupData = await _accountService_DL.getCompanyGroupData(employee.Email);
            //    companyName = companyGroupData?.CompanyName;
            //    companyId = companyGroupData?.CompanyId;
            //    //branchName = companyGroupData?.CompanyBranch?.CompanyBranchName;
            //    //branchId = companyGroupData?.CompanyBranch?.Id;
            //}

            var token = await GenerateToken(employee);

            EmployeeDto employeeDto = new EmployeeDto
            {
                Email = employee.Email,
                TenantSchema = employee.TenantSchema,

                //FirstName = employee.FirstName,
                //LastName = employee.LastName,
                //EmployeId = employeeId,
                //EmployeePhoto = employeePhoto,
                //CompanyName = companyName,
                //CompanyId = companyId,
                //BranchName = branchName,
                //BranchID = branchId,
                //EmployeeCode = employeeCode,
                //DepartmentName = departmentName,
                //DesignationName = designationName
            };

            //var employeeRoleLoginDtoList = employeeRoleData?
            //    .Select(roleData => new EmployeeRoleLoginDto
            //    {
            //        MenuID = roleData.MenuID,
            //        MenuName = roleData.MenuName,
            //        MenuDisplayName = roleData.MenuDisplayName,
            //        MenuPath = roleData.MenuPath,
            //        MenuParentId = roleData.MenuParentId,
            //        RoleName = roleData.RoleName,
            //        RoleDisplayName = roleData.RoleDisplayName,
            //    }).ToList() ?? new List<EmployeeRoleLoginDto>();

            return new LoginResponseDto
            {
                Employee = employeeDto,
                // employeeRoleLoginDtos = employeeRoleLoginDtoList,
                Token = token
            };
        }



        public async Task<EmployeeLoginResponseDto> EmployeeLoginDetail(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                throw new ArgumentNullException(nameof(Email), "Email must not be null or empty.");
            }

            var employee = await _accountService_DL.getEmployeeByEmailAsync(Email);
            if (employee == null)
            {
                // Log: employee not found
                return null;
            }

            var employeeRoleData = await _accountService_DL.getEmployeeRoleandMenuData(employee.Email);
            var employeeBasicData = await _accountService_DL.getEmployeeBasicData(employee.Email);

            // Initialize all variables with safe default values
            string? companyName = null;
            Guid? companyId = null;
            string? tenantSchema = employee?.TenantSchema;
            string? branchName = null;
            Guid? branchId = null;
            Guid? employeeId = null;

            if (employeeBasicData != null)
            {
                companyName = employeeBasicData.Company?.CompanyName;
                companyId = employeeBasicData.Company?.CompanyId;
                branchName = employeeBasicData.CompanyBranch?.CompanyBranchName;
                branchId = employeeBasicData.CompanyBranch?.Id;
                employeeId = employeeBasicData.EmployeeId;
                // Try getting employeeId from TempBatch if missing/empty
                if (employeeId == null || employeeId == Guid.Empty)
                {
                    Guid? identityUserId = Guid.TryParse(employee.Id, out var parsedId) ? parsedId : null;
                    var tempBatchEmployeeIds = await _accountService_DL.GetEmployeeIdFromTempBatchByEmailAsync(employee.Email, identityUserId);
                    if (tempBatchEmployeeIds != null && tempBatchEmployeeIds != Guid.Empty)
                    {
                        employeeId = tempBatchEmployeeIds;
                    }
                }
            }
            else
            {
                var companyGroupData = await _accountService_DL.getCompanyGroupData(employee.Email);
                companyName = companyGroupData?.CompanyName;
                companyId = companyGroupData?.CompanyId;

                var companyBranchData = await _accountService_DL.getCompanyBranchData(companyId);
                branchId = companyBranchData?.Id;
                branchName = companyBranchData?.CompanyBranchName;
                Guid? identityUserId = Guid.TryParse(employee.Id, out var parsedId) ? parsedId : null;
                var tempBatchEmployeeIds = await _accountService_DL.GetEmployeeIdFromTempBatchByEmailAsync(employee.Email, identityUserId);
                if (tempBatchEmployeeIds != null && tempBatchEmployeeIds != Guid.Empty)
                {
                    employeeId = tempBatchEmployeeIds;
                }
            }

            var employeeRoleLoginDtoList = employeeRoleData != null
                ? employeeRoleData.Select(roleData => new EmployeeRoleLoginDto
                {
                    MenuID = roleData.MenuID,
                    SrNo = roleData.SrNo,
                    MenuName = roleData.MenuName,
                    MenuDisplayName = roleData.MenuDisplayName,
                    MenuPath = roleData.MenuPath,
                    MenuParentId = roleData.MenuParentId,
                    RoleName = roleData.RoleName,
                    RoleDisplayName = roleData.RoleDisplayName,
                    Status = roleData.Status
                }).ToList()
                : new List<EmployeeRoleLoginDto>();

            var responseDto = new EmployeeLoginResponseDto
            {
                Email = employee.Email,
                Id = employee.Id,
                TenantSchema = tenantSchema,
                FirstName = employeeBasicData?.EmployeeFirstName ?? employee.FirstName,
                LastName = employeeBasicData?.EmployeeLastName ?? employee.LastName,
                EmployeId = employeeId,
                EmployeePhoto = employeeBasicData?.EmployeePersonalDetails?.SingleOrDefault()?.EmployeePhoto,
                CompanyName = companyName,
                CompanyId = companyId,
                BranchName = branchName,
                BranchID = branchId,
                EmployeeCode = employeeBasicData?.EmployeeCode,
                DepartmentName = employeeBasicData?.Department?.DepartmentName,
                DesignationName = employeeBasicData?.Designation?.DesignationName,
                employeeRoleLoginDtos = employeeRoleLoginDtoList
            };

            return responseDto;
        }




        public async Task<ChangePasswordResponseDto> ChangePasswordAsync(string email, string currentPassword, string newPassword)
        {
            var result = await _accountService_DL.ChangePasswordAsync(email, currentPassword, newPassword);

            return new ChangePasswordResponseDto
            {
                IsSuccessful = result.Succeeded,
                Errors = result.Errors?.Select(e => e.Description) ?? Enumerable.Empty<string>()
            };
        }



        public async Task<IdentityResult> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
            {
                // Sync to dbo.Employees
                var sql = @"
                    UPDATE [dbo].[Employees]
                    SET PasswordHash = @p0,
                        SecurityStamp = @p1,
                        ConcurrencyStamp = @p2
                    WHERE Email = @p3";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    user.PasswordHash,
                    user.SecurityStamp,
                    user.ConcurrencyStamp,
                    user.Email
                );

                // Sync to Tenant Schema
                if (!string.IsNullOrEmpty(user.TenantSchema) && user.TenantSchema.ToLower() != "dbo")
                {
                    var tenantSql = $@"
                        UPDATE [{user.TenantSchema}].[Employees]
                        SET PasswordHash = @p0,
                            SecurityStamp = @p1,
                            ConcurrencyStamp = @p2
                        WHERE Email = @p3";

                    await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(tenantSql,
                        user.PasswordHash,
                        user.SecurityStamp,
                        user.ConcurrencyStamp,
                        user.Email
                    );
                }
            }

            return result;
        }






        //public async Task<List<EmployeeRoleLoginDto>> GetMenusByEmailAsync(string email)
        //{
        //    // Get menus from the repository
        //    var menus = await _accountService_DL.GetMenusByEmailAsync(email);

        //    // Map to DTOs
        //    var result = menus.Select(menu => new EmployeeRoleLoginDto
        //    {
        //        MenuID = menu.MenuID,
        //        MenuName = menu.MenuName,
        //        MenuDisplayName = menu.MenuDisplayName,
        //        MenuPath = menu.MenuPath,
        //        MenuParentId = menu.MenuParentId,
        //        MenuParent = menu.MenuParent,

        //        //RoleName = menu.MenuRoleMappings.FirstOrDefault()?.RoleMaster.RoleName, // Assuming first role is valid
        //        //RoleDisplayName = menu.MenuRoleMappings.FirstOrDefault()?.RoleMaster.RoleDisplayName,
        //        //Status = menu.Status
        //    }).ToList();

        //    return result;
        //}






        private async Task<string> GenerateToken(Employee employee)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);
            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email , employee.Email),
                new Claim(JwtRegisteredClaimNames.Sub , employee.Id),
                new Claim(JwtRegisteredClaimNames.GivenName , employee.UserName),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.NameIdentifier, employee.Id)
            };

            // Add user roles to claims
            var userRoles = await GetUserRolesAsync(employee.Email);
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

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
            employeeContactDetail.Email = employee.Email;

            // Generate password if not provided
            string passwordToUse = userForEmployeeRegistrationWithContactRequestDto.Password;
            bool isAutoGeneratedPassword = false;

            if (string.IsNullOrWhiteSpace(passwordToUse))
            {
                passwordToUse = GenerateRandomPassword();
                isAutoGeneratedPassword = true;
            }

            var result = await EmployeerRegister(employee, passwordToUse, employeeContactDetail);

            if (result.Succeeded)
            {
                try
                {
                    string loginLink = _configuration["AppLinks:LoginLink"] ?? "https://fovestta.com/dist/#/login";
                    string emailSubject = "Welcome to Fovestta!";
                    string emailBody = $@"
                        <html>
                        <body>
                            <h2>Welcome, {employee.FirstName}!</h2>
                            <p>Your account has been created successfully.</p>
                            <p>Here are your login credentials:</p>
                            <p><strong>URL:</strong> <a href='{loginLink}'>{loginLink}</a></p>
                            <p><strong>Email:</strong> {employee.Email}</p>
                            <p><strong>Password:</strong> {passwordToUse}</p>
                            <br/>
                            <p>Please log in and update your password.</p>
                            <br/>
                            <p>Best regards,<br/>The Team</p>
                        </body>
                        </html>";

                    await _otpService.SendGenericEmailAsync(employee.Email, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WARNING] Failed to send credential email to '{employee.Email}': {ex.Message}");
                }
            }

            return new RegistrationResponseDto { IsSuccessfulRegistration = result.Succeeded, Errors = result.Errors.Select(e => e.Description) };
        }

        // Helper method to generate a random password that meets complexity requirements
        private static string GenerateRandomPassword(int length = 12)
        {
            const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
            const string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digitChars = "0123456789";
            const string specialChars = "!@#$%^&*()_+";
            const string allChars = lowerChars + upperChars + digitChars + specialChars;

            var random = new Random();
            var password = new char[length];

            // Ensure at least one of each required category
            password[0] = lowerChars[random.Next(lowerChars.Length)];
            password[1] = upperChars[random.Next(upperChars.Length)];
            password[2] = digitChars[random.Next(digitChars.Length)];
            password[3] = specialChars[random.Next(specialChars.Length)];

            // Fill the rest of the password
            for (int i = 4; i < length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // Shuffle the password
            return new string(password.OrderBy(c => random.Next()).ToArray());
        }

        public async Task<IdentityResult> EmployeerRegister(Employee employee, string password, EmployeeContactDetail employeeContactDetail)
        {
            // Ensure Employee object has required values before insertion
            // This prevents null/empty TenantSchema, FirstName, or LastName from being inserted
            if (string.IsNullOrWhiteSpace(employee.TenantSchema))
            {
                throw new Exception($"Employee registration failed: TenantSchema is required but was null or empty for employee with email '{employee.Email}'");
            }
            
            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                throw new Exception($"Employee registration failed: FirstName is required but was null or empty for employee with email '{employee.Email}'");
            }
            
            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                throw new Exception($"Employee registration failed: LastName is required but was null or empty for employee with email '{employee.Email}'");
            }

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                var result = await _accountService_DL.CreateEmployeeAsync(employee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                // Only create contact detail if it doesn't already exist (EmployeeContactDetailsId is empty)
                // If EmployeeContactDetailsId is provided, the contact was already created in bulk insert
                // and we should skip creating it to avoid duplicate key errors
                if (employeeContactDetail.EmployeeContactDetailsId == Guid.Empty)
                {
                    await _accountService_DL.CreateEmployeeContactAsync(employeeContactDetail);
                }

                await _SD_NemoDbContext.SaveChangesAsync();

                Console.WriteLine($"[INFO] SaveChangesAsync completed. Committing transaction for EmployeeId: {employee.Id}");
                await transaction.CommitAsync();
                Console.WriteLine($"[INFO] Transaction committed successfully for EmployeeId: {employee.Id}");
                
                // Log successful employee creation
                Console.WriteLine($"[SUCCESS] Employee created successfully in Employees table. EmployeeId: {employee.Id}, Email: {employee.Email}");
                Serilog.Log.Information($"Employee created successfully in Employees table. EmployeeId: {employee.Id}, Email: {employee.Email}");
                
                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                // Log the error with full details
                Console.WriteLine($"[ERROR] Failed to create employee in Employees table. EmployeeId: {employee.Id}, Email: {employee.Email}, Error: {ex.Message}");
                Serilog.Log.Error(ex, $"Failed to create employee in Employees table. EmployeeId: {employee.Id}, Email: {employee.Email}");
                
                throw;
            }
        }


        public async Task<List<RegistrationResponseDto>> BulkEmployeeRegisterWithContactID(List<EmployeeRegistrationWithContactRequestDto> usersForEmployeeRegistrationWithContactRequestDto)
        {
            var responses = new List<RegistrationResponseDto>();

            foreach (var userDto in usersForEmployeeRegistrationWithContactRequestDto)
            {
                try
                {
                    var employee = _mapper.Map<Employee>(userDto);
                    var employeeContactDetail = _mapper.Map<EmployeeContactDetail>(userDto);

                    var result = await _accountService_DL.EmployeerRegister(employee, userDto.Password);

                    employeeContactDetail.Email = employee.Email;
                    var contactResult = await _accountService_DL.CreateEmployeeContact(employeeContactDetail);

                    responses.Add(new RegistrationResponseDto
                    {
                        IsSuccessfulRegistration = result.Succeeded,
                        Errors = result.Succeeded ? null : result.Errors.Select(e => e.Description)
                    });
                }
                catch (Exception ex)
                {
                    responses.Add(new RegistrationResponseDto
                    {
                        IsSuccessfulRegistration = false,
                        Errors = new List<string> { ex.Message }
                    });
                }
            }

            return responses;
        }


        public async Task<Employee> GetOrAddUserAsync(string FirstName, string LastName, string email)
        {

            var existingUser = await _accountService_DL.GetUserByEmailAsync(email);

            if (existingUser != null)
            {

                existingUser.FirstName = FirstName ?? existingUser.FirstName;
                existingUser.LastName = LastName ?? existingUser.LastName;

                await _accountService_DL.UpdateUserAsync(existingUser);
                return existingUser;

            }
            var newUser = new Employee
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = email,
                //ProfilePicture = profilePicture,

            };

            await _accountService_DL.AddUserAsync(newUser);
            return newUser;
        }


        //public async Task<List<RegistrationResponseDto>> BulkRegister(List<BulkRegistrationRequestDto> employees)
        //{
        //    var responseList = new List<RegistrationResponseDto>();
        //    const string defaultPassword = "Nemo@123";

        //    foreach (var empDto in employees)
        //    {
        //        try
        //        {
        //            var employee = _mapper.Map<Employee>(empDto);

        //            var result = await _accountService_DL.EmployeerRegister(employee, defaultPassword);

        //            if (!result.Succeeded)
        //            {
        //                responseList.Add(new RegistrationResponseDto
        //                {
        //                    IsSuccessfulRegistration = false,
        //                    Errors = result.Errors.Select(e => e.Description).ToList()
        //                });
        //                continue;
        //            }

        //            var registeredEmployee = await _accountService_DL.GetEmployeeSchemaAsync(employee.Id);

        //            if (registeredEmployee == null)
        //            {
        //                responseList.Add(new RegistrationResponseDto
        //                {
        //                    IsSuccessfulRegistration = false,
        //                    Errors = new List<string> { "Employee not found after registration." }
        //                });
        //                continue;
        //            }


        //            await _accountService_DL.InsertOnboardingStatusAsync(registeredEmployee.Value.Email);
        //            var token = await _userManager.GenerateEmailConfirmationTokenAsync(employee);

        //            var encodedToken = HttpUtility.UrlEncode(token);
        //            var encodedEmail = HttpUtility.UrlEncode(registeredEmployee.Value.Email);
        //            var encodedSchema = HttpUtility.UrlEncode(registeredEmployee.Value.TenantSchema);

        //            string verificationLink =
        //                $"https://fovestta.com/dist/#/employee/createPassword?schema={encodedSchema}&token={encodedToken}&email={encodedEmail}";

        //            await _otpService.SendEmailLinkAsync(
        //                registeredEmployee.Value.Email,
        //                registeredEmployee.Value.FirstName,
        //                verificationLink
        //            );

        //            responseList.Add(new RegistrationResponseDto
        //            {
        //                IsSuccessfulRegistration = true,
        //                Errors = new List<string>()
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            // Error case
        //            responseList.Add(new RegistrationResponseDto
        //            {
        //                IsSuccessfulRegistration = false,
        //                Errors = new List<string> { ex.Message }
        //            });
        //        }
        //    }

        //    return responseList;
        //}


        public async Task<List<RegistrationResponseDto>> BulkRegister(List<BulkRegistrationRequestDto> employees)
        {
            var responseList = new List<RegistrationResponseDto>();

            foreach (var empDto in employees)
            {
                try
                {
                    var employee = _mapper.Map<Employee>(empDto);
                    string generatedPassword = GenerateRandomPassword();

                    var result = await _accountService_DL.EmployeerRegister(employee, generatedPassword);

                    if (!result.Succeeded)
                    {
                        responseList.Add(new RegistrationResponseDto
                        {
                            IsSuccessfulRegistration = false,
                            Errors = result.Errors.Select(e => e.Description).ToList()
                        });
                        continue;
                    }


                    var registeredEmployee = await _accountService_DL.GetEmployeeSchemaAsync(employee.Id);

                    if (registeredEmployee == null)
                    {
                        responseList.Add(new RegistrationResponseDto
                        {
                            IsSuccessfulRegistration = false,
                            Errors = new List<string> { "Employee not found after registration." }
                        });
                        continue;
                    }


                    try
                    {
                        await _accountService_DL.InsertOnboardingStatusAsync(registeredEmployee.Value.Email, empDto.InvitationDate ?? DateTime.UtcNow);
                    }
                    catch (Exception ex)
                    {

                        responseList.Add(new RegistrationResponseDto
                        {
                            IsSuccessfulRegistration = false,
                            Errors = new List<string> { "Failed to insert OnboardingStatus: " + ex.Message }
                        });
                        continue;
                    }

                    string loginLink = _configuration["AppLinks:LoginLink"] ?? "https://fovestta.com/dist/#/login";
                    string emailSubject = "Welcome to Fovestta!";
                    string emailBody = $@"
                        <html>
                        <body>
                            <h2>Welcome, {registeredEmployee.Value.FirstName}!</h2>
                            <p>Your account has been created successfully.</p>
                            <p>Here are your login credentials:</p>
                            <p><strong>URL:</strong> <a href='{loginLink}'>{loginLink}</a></p>
                            <p><strong>Email:</strong> {registeredEmployee.Value.Email}</p>
                            <p><strong>Password:</strong> {generatedPassword}</p>
                            <br/>
                            <p>Please log in and update your password.</p>
                            <br/>
                            <p>Best regards,<br/>The Team</p>
                        </body>
                        </html>";


                    await _otpService.SendGenericEmailAsync(
                        registeredEmployee.Value.Email,
                        emailSubject,
                        emailBody
                    );


                    responseList.Add(new RegistrationResponseDto
                    {
                        IsSuccessfulRegistration = true,
                        Errors = new List<string>()
                    });
                }
                catch (Exception ex)
                {

                    var inner = ex.InnerException?.Message;
                    responseList.Add(new RegistrationResponseDto
                    {
                        IsSuccessfulRegistration = false,
                        Errors = new List<string> { ex.Message + (inner != null ? " | Inner: " + inner : "") }
                    });
                }
            }

            return responseList;
        }


        public async Task<List<OnBoardstatus>> Getbustatus(string status)
        {
            var result = await _accountService_DL.Getbustatus(status);
            return result;
        }


        public async Task<List<OnBoardStatusDto>> GetBusStatuswithName(string status)
        {
            var result = await _accountService_DL.GetBusStatuswithName(status);
            return result;
        }



        public async Task<List<OnBoardStatusDto>> GetBusStatusemail(string status)
        {
            var result = await _accountService_DL.GetBusStatusemail(status);
            return result;
        }


        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;


            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            string generatedPassword = GenerateRandomPassword();
            
            var result = await _userManager.ResetPasswordAsync(user, token, generatedPassword);

            if (result.Succeeded)
            {
                // Sync to dbo.Employees
                var sql = @"
                    UPDATE [dbo].[Employees]
                    SET PasswordHash = @p0,
                        SecurityStamp = @p1,
                        ConcurrencyStamp = @p2
                    WHERE Email = @p3";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    user.PasswordHash,
                    user.SecurityStamp,
                    user.ConcurrencyStamp,
                    user.Email
                );

                // Sync to Tenant Schema
                if (!string.IsNullOrEmpty(user.TenantSchema) && user.TenantSchema.ToLower() != "dbo")
                {
                    var tenantSql = $@"
                        UPDATE [{user.TenantSchema}].[Employees]
                        SET PasswordHash = @p0,
                            SecurityStamp = @p1,
                            ConcurrencyStamp = @p2
                        WHERE Email = @p3";

                    await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(tenantSql,
                        user.PasswordHash,
                        user.SecurityStamp,
                        user.ConcurrencyStamp,
                        user.Email
                    );
                }

                string loginLink = _configuration["AppLinks:LoginLink"] ?? "https://fovestta.com/dist/#/login";
                string emailSubject = "Password Reset - New Credentials";
                string emailBody = $@"
                    <html>
                    <body>
                        <h2>Password Reset Successful</h2>
                        <p>Your password has been reset successfully.</p>
                        <p>Here are your new login credentials:</p>
                        <p><strong>URL:</strong> <a href='{loginLink}'>{loginLink}</a></p>
                        <p><strong>Email:</strong> {email}</p>
                        <p><strong>New Password:</strong> {generatedPassword}</p>
                        <br/>
                        <p>Please log in and update your password immediately.</p>
                        <br/>
                        <p>Best regards,<br/>The Team</p>
                    </body>
                    </html>";

                await _otpService.SendGenericEmailAsync(email, emailSubject, emailBody);
                return true;
            }
            
            return false;
        }


        public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var result = await _accountService_DL.ResetPasswordAsync(email, token, newPassword);

            return result;
        }

        //Group Tenant .........................x...................................x..........................................x........................................x..............................x
        public async Task<RegistrationResponseDto> CreateGroupTenant(GroupTenantMappingDto obj_GroupTenantMappingDto)
        {
            var obj_GroupTenantMapping = _mapper.Map<GroupTenantMapping>(obj_GroupTenantMappingDto);
            var result = await _accountService_DL.CreateGroupTenant(obj_GroupTenantMapping);

            RegistrationResponseDto RegistrationResponseDto = new RegistrationResponseDto();

            if (result != null)
            {
                RegistrationResponseDto.IsSuccessfulRegistration = true;
            }
            else
            {
                RegistrationResponseDto.Errors = new List<string> { "Failed to create shift" };
            }

            return RegistrationResponseDto;
        }




        public List<GroupTenantMappingDto> GroupTenantList(string email)
        {
            var groupTenantMappings = _accountService_DL.GroupTenantList(email);

            var groupTenantMappingDtos = _mapper.Map<List<GroupTenantMappingDto>>(groupTenantMappings);

            return groupTenantMappingDtos;
        }

        public async Task<GroupTenantMappingDto> GroupTenantById(Guid GroupTenantMappingId)
        {
            var GroupTenantByIdfromdb = await _accountService_DL.GroupTenantById(GroupTenantMappingId);
            GroupTenantMappingDto GroupTenantByIdfromdbDtos = _mapper.Map<GroupTenantMappingDto>(GroupTenantByIdfromdb);
            return GroupTenantByIdfromdbDtos;
        }



        public async Task<RegistrationResponseDto> GroupTenantUpdate(GroupTenantMappingDto GroupTenantMappingDto)
        {
            GroupTenantMapping GroupTenantMapping = _mapper.Map<GroupTenantMapping>(GroupTenantMappingDto);

            var result = await _accountService_DL.GroupTenantUpdate(GroupTenantMapping);
            RegistrationResponseDto RegistrationResponseDto = new RegistrationResponseDto();
            if (result != null)
            {
                RegistrationResponseDto.IsSuccessfulRegistration = true;
            }
            else
            {
                RegistrationResponseDto.Errors = new List<string>();
            }
            return RegistrationResponseDto;
        }

        public async Task<bool> DeleteGroupTenant(Guid GroupTenantMappingId)
        {
            var GroupTenantMappingToDelet = await _accountService_DL.DeleteGroupTenant(GroupTenantMappingId);
            return GroupTenantMappingToDelet != null;
        }



        public async Task<RegistrationResponseDto> RegistrationUnderGroupTenant(RegistrationGroupTenantDto userForRegistration)
        {
            var employee = _mapper.Map<Employee>(userForRegistration);
            var schemaName = employee.TenantSchema;

            var result = await _accountService_DL.GroupTenantRegister(employee, userForRegistration.Password, schemaName);

            // Only proceed with role assignment if user registration succeeded
            if (result.Succeeded)
            {
                // Fetch role and create employee role assignment
                var Role = await _accountService_DL.RoleByAdmin("Admin", schemaName);

                if (Role != null)
                {
                    var employeeRoleDto = new EmployeeRoleDto
                    {
                        Email = employee.Email,
                        RoleID = Role.RoleID,
                    };

                    var employeeRole = _mapper.Map<EmployeeRole>(employeeRoleDto);
                    await _accountService_DL.CreateEmployeeRole(employeeRole, schemaName);
                }
            }

            return new RegistrationResponseDto { IsSuccessfulRegistration = result.Succeeded, Errors = result.Errors.Select(e => e.Description) };
        }

        public async Task<(bool IsUpdated, string Message)> UpdateTenantSchemaAsync(string emailID, string tenantSchema, string companyName)
        {
            return await _accountService_DL.UpdateTenantSchemaAsync(emailID, tenantSchema, companyName);
        }



        public async Task<(bool IsRemoved, string Message)> RemoveTenantSchemaAsync(string EmailId)
        {
            return await _accountService_DL.RemoveTenantSchemaAsync(EmailId);
        }

        //public async Task<List<EmployeeGroupDto>> GetEmployeesByGroupTenantAsync(string? groupTenantName)
        //{
        //    var employees = await _accountService_DL.GetEmployeesGroupedByTenantAsync();

        //    // If filter is provided, apply it
        //    if (!string.IsNullOrEmpty(groupTenantName))
        //    {
        //        employees = employees
        //            .Where(e => e.GroupTenant.Equals(groupTenantName, StringComparison.OrdinalIgnoreCase))
        //            .ToList();
        //    }
        //    if (!string.IsNullOrEmpty(groupTenantName))
        //    {
        //        employees = employees
        //            .Where(e => !string.IsNullOrEmpty(e.GroupTenant) &&
        //                        e.GroupTenant.Equals(groupTenantName, StringComparison.OrdinalIgnoreCase))
        //            .ToList();
        //    }

        //    List<EmployeeGroupDto> groupedData = new();

        //    // Group by GroupTenant level
        //    var groupedByTenant = employees.GroupBy(e => e.GroupTenant);

        //    foreach (var group in groupedByTenant)
        //    {
        //        var employeeList = new List<EmployeeGroupTenantResponseDto>();

        //        // Group inside by TenantSchema
        //        var schemaGroups = group.GroupBy(x => x.TenantSchema);

        //        foreach (var schemaGroup in schemaGroups)
        //        {
        //            string schema = schemaGroup.Key!;

        //            // Get Employee Count from EmployeeBasicDetailes
        //            int employeeCount = await _accountService_DL.GetEmployeeCountBySchemaAsync(schema);

        //            // Get PayStatus + PayRunDate
        //            var (payStatus, payRunDate) = await _accountService_DL.GetPayStatusBySchemaAsync(schema);

        //            // Company Details by Schema
        //            var company = await _accountService_DL.GetCompanyDetailsBySchemaAsync(schema);

        //            foreach (var emp in schemaGroup)
        //            {
        //                employeeList.Add(new EmployeeGroupTenantResponseDto
        //                {
        //                    Id = emp.Id,
        //                    FirstName = emp.FirstName,
        //                    LastName = emp.LastName,
        //                    UserName = emp.UserName,
        //                    Email = emp.Email,

        //                    TenantSchema = schema,
        //                    EmployeeCount = employeeCount,
        //                    PayStatus = payStatus,
        //                    PayRunDate = payRunDate,

        //                    CompanyName = company?.CompanyName,
        //                    CompanyLogo = company?.Companylogo
        //                });
        //            }
        //        }

        //        groupedData.Add(new EmployeeGroupDto
        //        {
        //            GroupTenant = group.Key,
        //            Employees = employeeList
        //        });
        //    }

        //    //var groupedData = employees
        //    //    .GroupBy(e => e.GroupTenant)
        //    //    .Select(g => new EmployeeGroupDto
        //    //    {
        //    //        GroupTenant = g.Key,
        //    //        Employees = g.Select(e => new EmployeeGroupTenantResponseDto
        //    //        {
        //    //            Id = e.Id,
        //    //            FirstName = e.FirstName,
        //    //            LastName = e.LastName,
        //    //            UserName = e.UserName,
        //    //            Email = e.Email,
        //    //            TenantSchema = e.TenantSchema
        //    //        }).ToList()
        //    //    })
        //    //    .ToList();


        //    return groupedData;
        //}

        public async Task<List<EmployeeGroupDto>> GetEmployeesByGroupTenantAsync(string? groupTenantName)
        {
            var employees = await _accountService_DL.GetEmployeesGroupedByTenantAsync();

            // ✅ Filter safely (ignore nulls)
            if (!string.IsNullOrEmpty(groupTenantName))
            {
                employees = employees
                    .Where(e => !string.IsNullOrEmpty(e.GroupTenant) &&
                                e.GroupTenant.Equals(groupTenantName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            List<EmployeeGroupDto> groupedData = new();

            // ✅ Group safely, handle NULL or empty GroupTenant
            var groupedByTenant = employees
                .GroupBy(e => string.IsNullOrEmpty(e.GroupTenant) ? "Unassigned" : e.GroupTenant);

            foreach (var group in groupedByTenant)
            {
                var employeeList = new List<EmployeeGroupTenantResponseDto>();

                // Group inside by TenantSchema
                var schemaGroups = group
                    .Where(x => !string.IsNullOrEmpty(x.TenantSchema)) // skip null schema
                    .GroupBy(x => x.TenantSchema);

                foreach (var schemaGroup in schemaGroups)
                {
                    string schema = schemaGroup.Key!;

                    // Get Employee Count from EmployeeBasicDetailes
                    int employeeCount = await _accountService_DL.GetEmployeeCountBySchemaAsync(schema);

                    // Get PayStatus + PayRunDate
                    var (payStatus, payRunDate) = await _accountService_DL.GetPayStatusBySchemaAsync(schema);

                    // Company Details by Schema
                    var company = await _accountService_DL.GetCompanyDetailsBySchemaAsync(schema);

                    foreach (var emp in schemaGroup)
                    {
                        employeeList.Add(new EmployeeGroupTenantResponseDto
                        {
                            Id = emp.Id,
                            FirstName = emp.FirstName,
                            LastName = emp.LastName,
                            UserName = emp.UserName,
                            Email = emp.Email,

                            TenantSchema = schema,
                            EmployeeCount = employeeCount,
                            PayStatus = payStatus,
                            PayRunDate = payRunDate,

                            CompanyName = company?.CompanyName,
                            CompanyLogo = company?.Companylogo
                        });
                    }
                }

                groupedData.Add(new EmployeeGroupDto
                {
                    GroupTenant = group.Key,
                    Employees = employeeList
                });
            }

            return groupedData;
        }



        public async Task<LoginResponseDto> LoginGroupTenant(LoginGroupTenantDto userForLogin)
        {
            // Step 1: Check if email exists
            var employee = await _accountService_DL.GetEmployeeByEmailAsync(userForLogin.Email);
            if (employee == null)
            {
                return new LoginResponseDto { Errors = "Invalid email" };
            }

            // Step 2: Check GroupTenant match
            if (!string.Equals(employee.GroupTenant, userForLogin.GroupTenant, StringComparison.OrdinalIgnoreCase))
            {
                return new LoginResponseDto { Errors = "This user does not have authority to access the specified tenant." };
            }

            // Step 3: Validate password (only if provided)
            if (!string.IsNullOrWhiteSpace(userForLogin.Password))
            {
                var isValid = await _accountService_DL.CheckEmployeePasswordAsync(employee, userForLogin.Password);
                if (!isValid)
                {
                    return new LoginResponseDto { Errors = "Wrong password" };
                }
            }
            
            // Step 4: Generate token
            var token = await GenerateToken(employee);

            // Step 5: Prepare response DTO
            var employeeDto = new EmployeeDto
            {
                Email = employee.Email,
                TenantSchema = employee.TenantSchema
            };

            return new LoginResponseDto
            {
                Employee = employeeDto,
                Token = token
            };
        }





        public async Task<List<string>> SendOnboardingRemindersAsync(string type, string? email = null)
        {
            var sentTo = new List<string>();
            var progressList = await _accountService_DL.GetPendingOnboardingProgressAsync();

            if (!string.IsNullOrEmpty(email))
            {
                // Handle multiple emails separated by comma, and remove potential single quotes
                var distinctEmails = email.Split(',')
                                          .Select(e => e.Trim().Trim('\'', '"'))
                                          .Where(e => !string.IsNullOrEmpty(e))
                                          .Distinct(StringComparer.OrdinalIgnoreCase) // Use a custom comparer or ToList/HashSet
                                          .ToList();

                progressList = progressList.Where(x => distinctEmails.Any(target => target.Equals(x.Email, StringComparison.OrdinalIgnoreCase))).ToList();
            }

            string subject = "Action Required: Complete Your Onboarding";
            string loginLink = _configuration["AppLinks:LoginLink"] ?? "https://outsmarttechnology.com/"; // Fallback URL
            
            foreach (var item in progressList)
            {
                bool shouldSend = false;
                string body = "";

                if (type.Equals("NotStarted", StringComparison.OrdinalIgnoreCase))
                {
                    if (!item.HasStarted)
                    {
                        shouldSend = true;
                        
                        // Generate Verification/Onboarding Link similar to Bulk Registration
                        string verificationLink = loginLink; // Default
                        if (!string.IsNullOrEmpty(item.EmployeeId))
                        {
                            var emp = await _userManager.FindByIdAsync(item.EmployeeId);
                            if (emp != null)
                            {
                                var token = await _userManager.GenerateEmailConfirmationTokenAsync(emp);
                                var encodedToken = HttpUtility.UrlEncode(token);
                                var encodedEmail = HttpUtility.UrlEncode(item.Email);
                                var encodedSchema = HttpUtility.UrlEncode(item.TenantSchema);

                                string linkTemplate = _configuration["AppLinks:VerificationLink"];
                                if (!string.IsNullOrEmpty(linkTemplate))
                                {
                                    verificationLink = linkTemplate
                                        .Replace("{encodedSchema}", encodedSchema)
                                        .Replace("{encodedToken}", encodedToken)
                                        .Replace("{encodedEmail}", encodedEmail);
                                }
                            }
                        }

                        string firstName = !string.IsNullOrEmpty(item.FirstName) ? item.FirstName : "Employee";
                        body = $"Dear {firstName},<br/><br/>You have not yet started your onboarding process. Please click the link below to begin immediately:<br/><a href='{verificationLink}'>{verificationLink}</a><br/><b>This link will expire in 24 hours.</b><br/><br/>Thank you,<br/>HR Team";
                    }
                }
                else if (type.Equals("Incomplete", StringComparison.OrdinalIgnoreCase))
                {
                    if (item.HasStarted)
                    {
                        shouldSend = true;
                        string firstName = !string.IsNullOrEmpty(item.FirstName) ? item.FirstName : "Employee";
                        body = $"Dear {firstName},<br/><br/>You have started but not completed your onboarding process. Please log in and submit your forms:<br/><a href='{loginLink}'>{loginLink}</a><br/><br/>Thank you,<br/>HR Team";
                    }
                }

                if (shouldSend)
                {
                    try
                    {
                        await _otpService.SendGenericEmailAsync(item.Email, subject, body);
                        sentTo.Add(item.Email);
                    }
                    catch (Exception)
                    {
                        // Proceed to next
                    }
                }
            }
            return sentTo;
        }

        public async Task<bool> SendHRRemarkAsync(string email, string remark)
        {
            try
            {
                 var emp = await _accountService_DL.GetEmployeeByEmailAsync(email);
                 string firstName = emp != null && !string.IsNullOrEmpty(emp.FirstName) ? emp.FirstName : "Employee";

                 string subject = "Update Required: Onboarding Application";
                 string loginLink = _configuration["AppLinks:LoginLink"] ?? "https://outsmarttechnology.com/";
                 string body = $"Dear {firstName},<br/><br/>HR has reviewed your application and has the following remark:<br/><b>{remark}</b><br/><br/>Please log in to the portal and correct the information/documents:<br/><a href='{loginLink}'>{loginLink}</a><br/><br/>Thank you,<br/>HR Team";

                 await _otpService.SendGenericEmailAsync(email, subject, body);
                 return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> BulkResetPasswordAsync(List<string> emails)
        {
            var distinctEmails = emails.Distinct().ToList();
            int count = distinctEmails.Count;

            // Fire and forget background process
            _ = Task.Run(async () =>
            {
                try
                {
                    Serilog.Log.Information("Background BulkResetPassword started for {Count} emails.", count);
                    
                    // Limit concurrency to avoid overloading SMTP or DB connections
                    using var semaphore = new SemaphoreSlim(10); // Slightly lower concurrency for background safety
                    
                    var tasks = distinctEmails.Select(async email =>
                    {
                        await semaphore.WaitAsync();
                        try
                        {
                            using var scope = _serviceScopeFactory.CreateScope();
                            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Employee>>();
                            var otpService = scope.ServiceProvider.GetRequiredService<IOtpService_BL>();
                            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                            var user = await userManager.FindByEmailAsync(email);
                            if (user == null)
                            {
                                Serilog.Log.Warning("Background BulkResetPassword: User not found for {Email}", email);
                                return;
                            }

                            var token = await userManager.GeneratePasswordResetTokenAsync(user);
                            string generatedPassword = GenerateRandomPassword();
                            var result = await userManager.ResetPasswordAsync(user, token, generatedPassword);

                            if (result.Succeeded)
                            {
                                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
                                // Sync to dbo.Employees
                                var sql = @"
                                    UPDATE [dbo].[Employees]
                                    SET PasswordHash = @p0,
                                        SecurityStamp = @p1,
                                        ConcurrencyStamp = @p2
                                    WHERE Email = @p3";

                                await dbContext.Database.ExecuteSqlRawAsync(sql,
                                    user.PasswordHash,
                                    user.SecurityStamp,
                                    user.ConcurrencyStamp,
                                    user.Email
                                );

                                // Sync to Tenant Schema
                                if (!string.IsNullOrEmpty(user.TenantSchema) && user.TenantSchema.ToLower() != "dbo")
                                {
                                    var tenantSql = $@"
                                        UPDATE [{user.TenantSchema}].[Employees]
                                        SET PasswordHash = @p0,
                                            SecurityStamp = @p1,
                                            ConcurrencyStamp = @p2
                                        WHERE Email = @p3";

                                    await dbContext.Database.ExecuteSqlRawAsync(tenantSql,
                                        user.PasswordHash,
                                        user.SecurityStamp,
                                        user.ConcurrencyStamp,
                                        user.Email
                                    );
                                }

                                string loginLink = config["AppLinks:LoginLink"] ?? "https://fovestta.com/dist/#/login";
                                string emailSubject = "Account Credentials Update - Fovestta!";
                                string emailBody = $@"
                                    <html>
                                    <body>
                                        <h2>Your Account Credentials</h2>
                                        <p>Hello {user.FirstName},</p>
                                        <p>Your account password has been reset. Please find your updated login credentials below:</p>
                                        <p><strong>URL:</strong> <a href='{loginLink}'>{loginLink}</a></p>
                                        <p><strong>Email:</strong> {email}</p>
                                        <p><strong>Temporary Password:</strong> {generatedPassword}</p>
                                        <br/>
                                        <p>Please log in and update your password immediately for security purposes.</p>
                                        <br/>
                                        <p>Best regards,<br/>The Team</p>
                                    </body>
                                    </html>";

                                await otpService.SendGenericEmailAsync(email, emailSubject, emailBody);
                                Serilog.Log.Information("Background BulkResetPassword: Password reset and email sent for {Email}", email);
                            }
                            else
                            {
                                Serilog.Log.Error("Background BulkResetPassword: Failed for {Email}. Errors: {Errors}", 
                                    email, string.Join(", ", result.Errors.Select(e => e.Description)));
                            }
                        }
                        catch (Exception ex)
                        {
                            Serilog.Log.Error(ex, "Background BulkResetPassword: Exception for {Email}", email);
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    });

                    await Task.WhenAll(tasks);
                    Serilog.Log.Information("Background BulkResetPassword completed for {Count} emails.", count);
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, "Background BulkResetPassword: Fatal error in background task.");
                }
            });

            return $"Bulk password reset process has been initiated for {count} employees. Emails will be delivered in the background.";
        }

        public async Task<LoginResponseDto> VerifyTwoFactorAsync(VerifyTwoFactorDto verifyDto)
        {
            var user = await _userManager.FindByEmailAsync(verifyDto.Email);
            if (user == null) return new LoginResponseDto { Errors = "User not found" };

            var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider, verifyDto.Code);
            if (!isValid) return new LoginResponseDto { Errors = "Invalid verification code" };

            return new LoginResponseDto
            {
                Token = await GenerateToken(user),
                Employee = new EmployeeDto { Email = user.Email, TenantSchema = user.TenantSchema }
            };
        }

        public async Task<bool> UnblockUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return false;

            var result = await _userManager.SetLockoutEndDateAsync(user, null);
            if (result.Succeeded)
            {
                await _userManager.ResetAccessFailedCountAsync(user);

                // FORCE UPDATE [dbo].[Employees] as well
                try 
                {
                    var connection = _SD_NemoDbContext.Database.GetDbConnection();
                    var wasOpen = connection.State == System.Data.ConnectionState.Open;
                    if (!wasOpen) await connection.OpenAsync();

                    try
                    {
                        using (var command = connection.CreateCommand())
                        {
                            command.CommandText = @"
                                UPDATE [dbo].[Employees] 
                                SET LockoutEnd = NULL, AccessFailedCount = 0 
                                WHERE Email = @email";
                            
                            var parameter = command.CreateParameter();
                            parameter.ParameterName = "@email";
                            parameter.Value = email;
                            command.Parameters.Add(parameter);

                            await command.ExecuteNonQueryAsync();
                            Serilog.Log.Information("UnblockUserAsync: Explicitly unlocked user {Email} in [dbo].[Employees]", email);
                        }
                    }
                    finally
                    {
                        if (!wasOpen) await connection.CloseAsync();
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, "UnblockUserAsync: Failed to update [dbo].[Employees] for {Email}", email);
                }

                return true;
            }
            return false;
        }

        public async Task<List<string>> GetUserRolesAsync(string email)
        {
            try
            {
                // Get the user to find their tenant schema
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    Serilog.Log.Warning("GetUserRolesAsync: User not found for email {Email}", email);
                    return new List<string>();
                }

                // If no tenant schema, try dbo schema as fallback
                var tenantSchema = user.TenantSchema;
                if (string.IsNullOrEmpty(tenantSchema))
                {
                    Serilog.Log.Warning("GetUserRolesAsync: No TenantSchema for user {Email}, using dbo", email);
                    tenantSchema = "dbo";
                }

                // Query roles from the user's tenant schema using raw SQL
                var connection = _SD_NemoDbContext.Database.GetDbConnection();
                var roles = new List<string>();
                
                var wasOpen = connection.State == System.Data.ConnectionState.Open;
                if (!wasOpen)
                {
                    await connection.OpenAsync();
                }

                try
                {
                    using (var command = connection.CreateCommand())
                    {
                        // Use parameterized query with dynamic schema
                        command.CommandText = $@"
                            SELECT r.RoleName
                            FROM [{tenantSchema}].EmployeeRoles er
                            JOIN [{tenantSchema}].Role r ON er.RoleID = r.RoleID
                            WHERE er.Email = @email";
                        
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@email";
                        parameter.Value = email;
                        command.Parameters.Add(parameter);
                        
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                roles.Add(reader.GetString(0));
                            }
                        }
                    }
                }
                finally
                {
                    if (!wasOpen && connection.State == System.Data.ConnectionState.Open)
                    {
                        await connection.CloseAsync();
                    }
                }

                Serilog.Log.Information("GetUserRolesAsync: Found {Count} roles for {Email} in schema {Schema}", 
                    roles.Count, email, tenantSchema);
                
                return roles;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error fetching roles for user {Email}", email);
                return new List<string>();
            }
        }

        public async Task<bool> SetTwoFactorEnabledAsync(string email, bool enabled)
        {
            try
            {
                Serilog.Log.Information("SetTwoFactorEnabledAsync: Setting 2FA to {Enabled} for {Email}", enabled, email);

                // Find the user
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    Serilog.Log.Warning("SetTwoFactorEnabledAsync: User not found for email {Email}", email);
                    return false;
                }

                // Update via UserManager (updates tenant schema)
                var result = await _userManager.SetTwoFactorEnabledAsync(user, enabled);
                if (!result.Succeeded)
                {
                    Serilog.Log.Error("SetTwoFactorEnabledAsync: Failed to update 2FA for {Email}. Errors: {Errors}",
                        email, string.Join(", ", result.Errors.Select(e => e.Description)));
                    return false;
                }

                // FORCE UPDATE [dbo].[Employees] as well
                try
                {
                    var connection = _SD_NemoDbContext.Database.GetDbConnection();
                    var wasOpen = connection.State == System.Data.ConnectionState.Open;
                    if (!wasOpen) await connection.OpenAsync();

                    try
                    {
                        using (var command = connection.CreateCommand())
                        {
                            command.CommandText = @"
                                UPDATE [dbo].[Employees] 
                                SET TwoFactorEnabled = @enabled 
                                WHERE Email = @email";

                            var enabledParam = command.CreateParameter();
                            enabledParam.ParameterName = "@enabled";
                            enabledParam.Value = enabled;
                            command.Parameters.Add(enabledParam);

                            var emailParam = command.CreateParameter();
                            emailParam.ParameterName = "@email";
                            emailParam.Value = email;
                            command.Parameters.Add(emailParam);

                            await command.ExecuteNonQueryAsync();
                            Serilog.Log.Information("SetTwoFactorEnabledAsync: Updated 2FA to {Enabled} for {Email} in [dbo].[Employees]",
                                enabled, email);
                        }
                    }
                    finally
                    {
                        if (!wasOpen) await connection.CloseAsync();
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, "SetTwoFactorEnabledAsync: Failed to update [dbo].[Employees] for {Email}", email);
                    // Don't return false here - tenant schema was updated successfully
                }

                Serilog.Log.Information("SetTwoFactorEnabledAsync: Successfully set 2FA to {Enabled} for {Email}", enabled, email);
                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "SetTwoFactorEnabledAsync: Error setting 2FA for {Email}", email);
                return false;
            }
        }
    }
}


