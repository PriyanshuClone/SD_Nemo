using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IAccountService_BL _accountService_BL;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAccountService_BL accountService_BL, ILogger<AccountController> logger)
        {
            _accountService_BL = accountService_BL;
            _logger = logger;
        }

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
        public async Task<LoginResponseDto> Login([FromBody] LoginRequestDto userForLogin)
        {

            if (userForLogin == null || !ModelState.IsValid)
                return new LoginResponseDto { Errors = "Invalid Employee Name  or Password" };


            return await _accountService_BL.Login(userForLogin);


        }

        [HttpPost("AssignRole")]
        public async Task<bool> AssignRole([FromBody] RoleRequestDto roleRequestDto)
        {
            return await _accountService_BL.AssignRole(roleRequestDto);
        }

        [AllowAnonymous]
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


    }
}
