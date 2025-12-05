using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using System;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {

        private readonly ICompanyService_BL _companyService_BL;
        private readonly ILogger<CompanyController> _logger;


        public CompanyController(ICompanyService_BL companyService_BL, ILogger<CompanyController> logger)
        {
            _companyService_BL = companyService_BL;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("CreatCompanyRegitration")]
        public async Task<IActionResult> CreatCompanyRegitration([FromBody] CompanyWithGroupRegitrationDto obj_CompanyRequestDto)
        {
            _logger.LogInformation("CreateCompany in controller with Request{CompanyRequestDto}", obj_CompanyRequestDto);
            if (obj_CompanyRequestDto == null || !ModelState.IsValid)
                return BadRequest();

            _logger.LogInformation("CreateCompany called in Bal method ..");
            var result = await _companyService_BL.CreatCompanyRegitration(obj_CompanyRequestDto);


            if (!result.IsSuccessfulCompanyCreate)
            {
                _logger.LogError("failed data {result}..", result);
                return StatusCode(500, new CompanyResponseDto { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                _logger.LogInformation("Successfully  retreive data with response{result}", result);
                return StatusCode(200);
            }



        }



        [HttpPost("CreateCompany")]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyRequestDto obj_CompanyRequestDto)
        {
            _logger.LogInformation("CreateCompany in controller with Request{CompanyRequestDto}", obj_CompanyRequestDto);
            if (obj_CompanyRequestDto == null || !ModelState.IsValid) 
                return BadRequest();

            _logger.LogInformation("CreateCompany called in Bal method ..");
            var result = await _companyService_BL.CreateCompany(obj_CompanyRequestDto);


            if (!result.IsSuccessfulCompanyCreate) 
            {
                _logger.LogError("failed data {result}..", result);
                return StatusCode(500, new CompanyResponseDto { Errors = result.Errors });
               // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                _logger.LogInformation("Successfully  retreive data with response{result}", result);
                return StatusCode(200);
            }

           

        }
        [AllowAnonymous]
        [HttpGet("CompanyList")]
        public List<CompanyResponseFiledDto> CompanyList()
        {
            _logger.LogInformation("called  CompanyList method controller...");

            _logger.LogInformation("CompanyList in BAL  start here...");
            var result= _companyService_BL.CompanyList();

            _logger.LogInformation("successfully data  CompanyList in controller with response{result}", result);
            return result;
        }
        [AllowAnonymous]
        [HttpGet("GetAllCompanies")]
        public IActionResult GetAllCompanies()
        {
            _logger.LogInformation("GetAllCompanies endpoint called in controller...");

            try
            {
                var result = _companyService_BL.CompanyList();
                _logger.LogInformation("GetAllCompanies successfully retrieved {Count} companies", result?.Count ?? 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all companies");
                return StatusCode(500, new { error = "An error occurred while retrieving companies", message = ex.Message });
            }
        }

        [HttpGet("CompanyById")]

        public async Task<ActionResult<CompanyResponseFiledDto>> CompanyById(Guid guidCompanyId)
        {
            _logger.LogInformation("CompanyById in Controller start here with {guidCompanyId}", guidCompanyId);

            _logger.LogInformation(" called  _companyService_BL.CompanyById ..");
            var CompanyResponseFiledDto = await _companyService_BL.CompanyById(guidCompanyId);
            if (CompanyResponseFiledDto == null)
            {
                _logger.LogError("failed to fetch data {CompanyResponseFiledDto}", CompanyResponseFiledDto);
                return NotFound("invalid Id");
            }
            _logger.LogInformation("successfully data with response{CompanyResponseFiledDto}", CompanyResponseFiledDto);
            return (CompanyResponseFiledDto);
        }


        [HttpPut("CompanyUpdate")]
        public async Task<ActionResult> CompanyUpdate([FromBody] CompanyRequestDto companyRequestDto)
        {
            _logger.LogInformation("CompanyUpdate in Controller  start here  with Request{companyRequestDto}..", companyRequestDto);
            if (companyRequestDto.CompanyId == null || !ModelState.IsValid)
            {
                _logger.LogError("failed to fetch {companyRequestDto}", companyRequestDto);
                return BadRequest();
            }

            _logger.LogInformation(" Called _companyService_BL.CompanyUpdate..");
            var result= await _companyService_BL.CompanyUpdate(companyRequestDto);

            _logger.LogInformation("CompanyUpdate in Controller  end here  with Response{result}..", result);
            return Ok(result);
        }


        [HttpDelete("DeleteCompany")]
        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            _logger.LogInformation("DeleteCompany in controller start here..with id {guidCompanyId}", guidCompanyId);

            _logger.LogInformation("called  _companyService_BL.DeleteCompany ..");
            var CompanyToDelet = await _companyService_BL.DeleteCompany(guidCompanyId);

            _logger.LogInformation("DeleteCompany in controller end here..with response {CompanyToDelet}", CompanyToDelet);

            return CompanyToDelet;

        }

        [AllowAnonymous]
        [HttpGet("CheckCompanyNameExists")]
        public async Task<IActionResult> CheckCompanyNameExists([FromQuery] string companyName)
        {
            _logger.LogInformation("CheckCompanyNameExists in controller start here with companyName: {CompanyName}", companyName);

            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogWarning("Company name is null or empty");
                return BadRequest(new { message = "Company name is required" });
            }

            _logger.LogInformation("called  _companyService_BL.CheckCompanyNameExists ..");
            var exists = await _companyService_BL.CheckCompanyNameExists(companyName);

            _logger.LogInformation("CheckCompanyNameExists in controller end here with result: {Exists}", exists);

            return Ok(new { exists = exists });
        }



    }
}
