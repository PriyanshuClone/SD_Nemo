using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SD.Nemo.BAL;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IAccountService_BL _accountService_BL;
        private readonly ILogger<AccountController> _logger;
        private readonly JwtOptions _jwtOptions;
        private readonly IOtpService_BL _otpService;

        public AccountController(IAccountService_BL accountService_BL, ILogger<AccountController> logger, IOptions<JwtOptions> jwtOptions, IOtpService_BL otpService)
        {
            _accountService_BL = accountService_BL;
            _logger = logger;
            _jwtOptions = jwtOptions.Value;
            _otpService = otpService;
        }
        //this is Updated code of registration

        [AllowAnonymous]
        [HttpPost("Registration")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDto userForRegistration)
        {
            _logger.LogInformation("Registration start from here");
            if (userForRegistration == null || !ModelState.IsValid)
                return BadRequest();

            var result = await _accountService_BL.Register(userForRegistration);

            if (!result.IsSuccessfulRegistration)
            {
                _logger.LogError("Issue in Registration");
                return BadRequest(new RegistrationResponseDto { Errors = result.Errors });
            }
            _logger.LogInformation("Registration end here");
            return StatusCode(200);
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto userForLogin)
        {
            try
            {
                _logger.LogInformation("Login start from here");
                
                if (userForLogin == null || !ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid login request - null or invalid model state");
                    // Check if email validation failed specifically
                    if (userForLogin != null && !string.IsNullOrEmpty(userForLogin.Email) && 
                        ModelState.ContainsKey("Email") && ModelState["Email"]?.Errors?.Count > 0)
                    {
                        return BadRequest(new LoginResponseDto { Errors = "Invalid email" });
                    }
                    return BadRequest(new LoginResponseDto { Errors = "Invalid request data" });
                }

                var response = await _accountService_BL.Login(userForLogin);

                // Check if login was successful
                if (!string.IsNullOrEmpty(response.Errors))
                {
                    _logger.LogWarning("Login failed for email: {Email}", userForLogin.Email);
                    return Unauthorized(new LoginResponseDto { Errors = response.Errors });
                }

                _logger.LogInformation("Login successful for email: {Email}", userForLogin.Email);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during login for email: {Email}", userForLogin?.Email);
                return StatusCode(500, new LoginResponseDto { Errors = "An error occurred while processing your login request. Please try again later." });
            }
        }

        [HttpGet("GetEmployeeLoginDetail")]
        public async Task<IActionResult> GetEmployeeLoginDetail([FromQuery] string email)
        {
            var result = await _accountService_BL.EmployeeLoginDetail(email);

            if (result == null)
            {

                return BadRequest(new { message = "We did not find your email ID in the system." });

            }

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _accountService_BL.ChangePasswordAsync(
                model.Email,
                model.CurrentPassword,
                model.NewPassword
            );

            if (result.IsSuccessful) // ? use IsSuccessful from ChangePasswordResponseDto
                return Ok(new { Message = "Password changed successfully." });

            return BadRequest(result.Errors);
        }




        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] Google_login model)
        {
            _logger.LogInformation("GoogleLogin start from here{Google_login}", model);
            var idToken = model.IdToken;

            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new string[] { "695734652355-667b47jgnrh0tj08lqns6m7l023vj280.apps.googleusercontent.com" }
            };

            try
            {
                var result = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

                if (result is null)
                {
                    return BadRequest(new { message = "Invalid Google token." });
                }

                var nameParts = result.Name?.Split(' ', 2);
                var firstName = nameParts?[0];
                var lastName = nameParts?.Length > 1 ? nameParts[1] : null;

                var user = await _accountService_BL.GetOrAddUserAsync(firstName, lastName, result.Email);


                var token = GenerateToken(new Employee
                {
                    Email = result.Email,
                    Id = result.Subject,
                    UserName = result.Name
                });

                _logger.LogInformation("GoogleLogin end here");

                return Ok(new
                {
                    token = token,
                    name = user.FirstName + " " + user.LastName,
                    email = user.Email,
                });

            }
            catch (Exception ex)
            {

                return BadRequest(new { message = "Google login validation failed.", error = ex.Message });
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


        [HttpPost("AssignRole")]
        public async Task<bool> AssignRole([FromBody] RoleRequestDto roleRequestDto)
        {
            return await _accountService_BL.AssignRole(roleRequestDto);
        }

        [HttpPost("EmployeeRegisterWithContactID")]
        public async Task<IActionResult> EmployeeRegisterWithContactID([FromBody] EmployeeRegistrationWithContactRequestDto userForEmployeeRegistrationWithContactRequestDto)
        {
            if (userForEmployeeRegistrationWithContactRequestDto == null || !ModelState.IsValid)
                return BadRequest();


            var result = await _accountService_BL.EmployeeRegisterWithContactID(userForEmployeeRegistrationWithContactRequestDto);
            if (!result.IsSuccessfulRegistration)
            {

                return BadRequest(new RegistrationResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }



        [HttpPost("BulkRegisterEmployeesWithContact")]
        public async Task<IActionResult> BulkRegisterEmployeesWithContact([FromBody] List<EmployeeRegistrationWithContactRequestDto> employees)
        {
            if (employees == null || !employees.Any())
                return BadRequest("At least one employee registration is required.");

            var result = await _accountService_BL.BulkEmployeeRegisterWithContactID(employees);
            return Ok(result);
        }




        [HttpPost("SendOtp")]
        public async Task<IActionResult> SendOtp([FromQuery] string email, [FromQuery] string method = "email")
        {
            await _otpService.SendOtpAsync(email, method);
            return Ok(new { message = "OTP sent via email" });
        }
        //[AllowAnonymous]
        //[HttpPost("VerifyOtpAndChangePassword")]
        //public async Task<IActionResult> VerifyOtpAndChangePassword([FromBody] VerifyOtpRequestDto model)
        //{
        //    if (!_otpService.VerifyOtp(model.Email, model.Otp))
        //        return BadRequest("Invalid or expired OTP.");

        //    var result = await _accountService_BL.ChangePasswordAsync(
        //        model.Email,
        //        model.CurrentPassword,
        //        model.NewPassword
        //    );

        //    if (result.Succeeded)
        //        return Ok("Password changed successfully.");

        //    return BadRequest(result.Errors);
        //}




        [HttpPost("BulkRegistration")]
        public async Task<IActionResult> BulkRegister([FromBody] List<BulkRegistrationRequestDto> employees)
        {
            if (employees == null || !employees.Any())
                return BadRequest("No employees provided for registration.");

            try
            {
                var result = await _accountService_BL.BulkRegister(employees);

                if (result.Any(r => !r.IsSuccessfulRegistration))
                {
                    return StatusCode(500, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while registering employees.",
                    details = ex.Message
                });
            }
        }







        [AllowAnonymous]
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new ForgotPasswordResponseDto 
                { 
                    IsSuccessful = false, 
                    Errors = new[] { "Email is required." } 
                });
            }

            var result = await _accountService_BL.ForgotPasswordAsync(email);
            if (!result)
            {
                return BadRequest(new ForgotPasswordResponseDto 
                { 
                    IsSuccessful = false, 
                    Errors = new[] { "User not found." } 
                });
            }

            return Ok(new ForgotPasswordResponseDto 
            { 
                IsSuccessful = true, 
                Message = "A new unique password has been generated and sent to your email." 
            });
        }

        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string email)
        {
            // Update: Since the requirement is to generate passwords, we ignore token and newPassword from user
            // and instead use the ForgotPassword logic to generate and email a new one.
            var result = await _accountService_BL.ForgotPasswordAsync(email);
            if (!result)
                return BadRequest("User not found.");

            return Ok("A new unique password has been generated and sent to your email.");
        }

        [AllowAnonymous]
        [HttpPost("CreatePassword")]
        public async Task<IActionResult> CreatePassword(string email)
        {
            // CreatePassword now follows the same logic: generate and email.
            var result = await _accountService_BL.ForgotPasswordAsync(email);
            if (!result)
                return BadRequest("User not found.");

            return Ok("A unique password has been created and sent to your email.");
        }




        [HttpGet("Getonboardstatus")]
        public async Task<IActionResult> Getonboardstatus(string status)
        {
            var result = await _accountService_BL.Getbustatus(status);
            return Ok(result);
        }




        [HttpGet("GetONboardStatuswithName")]
        public async Task<IActionResult> Getonboardstatuswithname(string status)
        {
            var result = await _accountService_BL.GetBusStatuswithName(status);
            return Ok(result);
        }


        [HttpGet("GetBusStatusemail")]
        public async Task<IActionResult> GetBusStatusemail(string status)
        {
            var result = await _accountService_BL.GetBusStatusemail(status);
            return Ok(result);
        }




        //GroupTenant Mapping ..........................x..............................x...............................x...............................x....................................x

        [HttpPost("CreateGroupTenant")]
        public async Task<IActionResult> CreateGroupTenant([FromBody] GroupTenantMappingDto obj_GroupTenantMappingDto)
        {
            if (obj_GroupTenantMappingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _accountService_BL.CreateGroupTenant(obj_GroupTenantMappingDto);


            if (!result.IsSuccessfulRegistration)
            {

                return BadRequest(new RegistrationResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("GroupTenantList")]
        public ActionResult<List<GroupTenantMappingDto>> GroupTenantList([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email parameter is required.");

            var result = _accountService_BL.GroupTenantList(email);

            if (result == null || !result.Any())
                return NotFound("No records found for the provided email.");

            return Ok(result);
        }

        [HttpGet("GroupTenantById")]

        public async Task<ActionResult<GroupTenantMappingDto>> GroupTenantById(Guid GroupTenantMappingId)
        {
            var groupTenantMappingDto = await _accountService_BL.GroupTenantById(GroupTenantMappingId);
            if (groupTenantMappingDto == null)
            {
                return NotFound("invalid Id");
            }
            return (groupTenantMappingDto);
        }





        [HttpPut("GroupTenantUpdate")]
        public async Task<ActionResult> GroupTenantUpdate([FromBody] GroupTenantMappingDto groupTenantMappingDto)
        {
            if (groupTenantMappingDto.GroupTenantMappingId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _accountService_BL.GroupTenantUpdate(groupTenantMappingDto);
            return NoContent();
        }


        [HttpDelete("DeleteGroupTenant")]
        public async Task<bool> DeleteGroupTenant(Guid GroupTenantMappingId)
        {
            var GroupTenantMappingIdToDelet = await _accountService_BL.DeleteGroupTenant(GroupTenantMappingId);

            return GroupTenantMappingIdToDelet;

        }

        [HttpPost("RegistrationUnderGroupTenant")]
        public async Task<IActionResult> RegistrationUnderGroupTenant([FromBody] RegistrationGroupTenantDto userForRegistration)
        {
            _logger.LogInformation("Registration start from here");
            if (userForRegistration == null || !ModelState.IsValid)
                return BadRequest();

            var result = await _accountService_BL.RegistrationUnderGroupTenant(userForRegistration);

            if (!result.IsSuccessfulRegistration)
            {
                _logger.LogError("Issue in Registration");
                return BadRequest(new RegistrationResponseDto { Errors = result.Errors });
            }
            _logger.LogInformation("Registration end here");
            return StatusCode(200);
        }


        [HttpPut("UpdateTenantControl")]
        [HttpGet("UpdateTenantControl")]
        public async Task<IActionResult> UpdateTenantControl([FromQuery] string EmailID, [FromQuery] string tenantSchema, [FromQuery] string companyName)
        {
            if (string.IsNullOrWhiteSpace(EmailID))
                return BadRequest("Email ID cannot be empty.");

            if (string.IsNullOrWhiteSpace(tenantSchema))
                return BadRequest("Tenant schema cannot be empty.");

            if (string.IsNullOrWhiteSpace(companyName))
                return BadRequest("Company name cannot be empty.");

            var (isUpdated, message) = await _accountService_BL.UpdateTenantSchemaAsync(EmailID, tenantSchema, companyName);

            if (!isUpdated)
                return BadRequest(message);

            return Ok(message);
        }




        [HttpPut("RemoveTenantControl")]
        public async Task<IActionResult> RemoveTenantControl(string EmailID)
        {
            var (isRemoved, message) = await _accountService_BL.RemoveTenantSchemaAsync(EmailID);
            if (!isRemoved)
                return BadRequest(message);

            return Ok(message);
        }



        [HttpGet("groupbytenant")]
        public async Task<IActionResult> GetEmployeesGroupedByTenant([FromQuery] string? groupTenantName)
        {
            var result = await _accountService_BL.GetEmployeesByGroupTenantAsync(groupTenantName);

            if (result == null || !result.Any())
                return NotFound("No employees found.");

            return Ok(result);
        }


        [HttpPost("LoginGroupTenant")]
        public async Task<IActionResult> LoginGroupTenant([FromBody] LoginGroupTenantDto userForLogin)
        {
            try
            {
                _logger.LogInformation("Login attempt started");

                if (userForLogin == null || !ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid login request - null or invalid model state");
                    return BadRequest(new LoginResponseDto { Errors = "Invalid request data." });
                }

                var response = await _accountService_BL.LoginGroupTenant(userForLogin);

                // Check if login was successful
                if (!string.IsNullOrEmpty(response.Errors))
                {
                    _logger.LogWarning("Login failed for email: {Email}, GroupTenant: {GroupTenant}", userForLogin.Email, userForLogin.GroupTenant);
                    return Unauthorized(new LoginResponseDto { Errors = response.Errors });
                }

                _logger.LogInformation("Login attempt completed successfully for email: {Email}", userForLogin.Email);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during login for email: {Email}", userForLogin?.Email);
                return StatusCode(500, new LoginResponseDto { Errors = "An error occurred while processing your login request. Please try again later." });
            }
        }




        [HttpPost("RemindNotStarted")]
        public async Task<IActionResult> RemindNotStarted([FromQuery] string? email = null)
        {
            var sentTo = await _accountService_BL.SendOnboardingRemindersAsync("NotStarted", email);
            return Ok(new { Message = "Reminders sent.", RecipientCount = sentTo.Count, Recipients = sentTo });
        }

        [HttpPost("RemindIncomplete")]
        public async Task<IActionResult> RemindIncomplete([FromQuery] string? email = null)
        {
            var sentTo = await _accountService_BL.SendOnboardingRemindersAsync("Incomplete", email);
            return Ok(new { Message = "Reminders sent.", RecipientCount = sentTo.Count, Recipients = sentTo });
        }

        [HttpPost("SendHRRemark")]
        public async Task<IActionResult> SendHRRemark([FromBody] HRRemarkRequestDto request)
        {
             if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Remark))
                return BadRequest("Email and Remark are required.");

             var sent = await _accountService_BL.SendHRRemarkAsync(request.Email, request.Remark);
             if (sent)
                 return Ok(new { Message = "Remark sent successfully." });
             else
                 return StatusCode(500, new { Message = "Failed to send email." });
        }

        [HttpPost("BulkResetPassword")]
        public async Task<IActionResult> BulkResetPassword([FromBody] List<string> emails)
        {
            if (emails == null || !emails.Any())
                return BadRequest("No emails provided.");

            var result = await _accountService_BL.BulkResetPasswordAsync(emails);
            return Ok(result);
        }
    }
}
