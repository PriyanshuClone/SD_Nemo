using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyStatutoryIdentityController : ControllerBase
    {

        private readonly ICompanyStatutoryIdentity_BL _CompanyStatutoryIdentity_BL;
        private readonly ILogger<CompanyStatutoryIdentityController> _Logger;
        public CompanyStatutoryIdentityController(ICompanyStatutoryIdentity_BL companyStatutoryIdentity_BL, ILogger<CompanyStatutoryIdentityController> logger)
        {
            _CompanyStatutoryIdentity_BL = companyStatutoryIdentity_BL;
            _Logger = logger;
        }

        [HttpPost("CreateCompanyStatutoryIdentity")]
        public async Task<IActionResult> CreateCompanyStatutoryIdentity([FromBody] CompanyStatutoryIdentityDto obj_CompanyStatutoryIdentityDto)
        {
            _Logger.LogInformation("CreateCompanyStatutoryIdentity in Controller with Request{obj_CompanyStatutoryIdentityDto}", obj_CompanyStatutoryIdentityDto);
            if (obj_CompanyStatutoryIdentityDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyStatutoryIdentity_BL.CreateCompanyStatutoryIdentity(obj_CompanyStatutoryIdentityDto);

            if (!result.IsSuccessfulCompanyStatutory)
            {
                _Logger.LogError("failed to create data{result.Errors}", result.Errors);
                return BadRequest(new CompanyStatutoryIdentityResponseDto { Errors = result.Errors });
            }

            _Logger.LogInformation("CreateCompanyStatutoryIdentity in Controller with Response{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }

        [HttpGet("CompanyStatutoryList")]
        public List<CompanyStatutoryIdentityDto> CompanyStatutoryList()
        {
            _Logger.LogInformation("CompanyStatutoryList in controller start here..");
            var result= _CompanyStatutoryIdentity_BL.CompanyStatutoryList();

            _Logger.LogInformation("CompanyStatutoryList in controller end here with response{result}..",result);

            return result;
        }



        [HttpGet("CompanyStatutoryListByCompanyBranchId")]
        public List<CompanyStatutoryIdentityDto> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            _Logger.LogInformation(" CompanyStatutoryListByCompanyBranchId in controller with Request{CompanyBranchId}", CompanyBranchId);
            var result= _CompanyStatutoryIdentity_BL.CompanyStatutoryListByCompanyBranchId(CompanyBranchId);

            _Logger.LogInformation(" CompanyStatutoryListByCompanyBranchId in controller with Response{result}", result);
            return result;
        }


        [HttpGet("CompanyStatutoryById")]

        public async Task<ActionResult<CompanyStatutoryIdentityDto>> CompanyStatutoryById(Guid Id)
        {
            _Logger.LogInformation("CompanyStatutoryById in controller with Request{Id}" , Id);
            var CompanyStatutoryIdentityDto = await _CompanyStatutoryIdentity_BL.CompanyStatutoryById(Id);
            if (CompanyStatutoryIdentityDto == null)
            {
                _Logger.LogWarning("CompanyStatutoryById: No data found for Id {Id}", Id);
                return NotFound("invalid Id");
            }
            _Logger.LogInformation("CompanyStatutoryById in controller with Response{CompanyStatutoryIdentityDto}", CompanyStatutoryIdentityDto);

            return (CompanyStatutoryIdentityDto);
        }


        [HttpPut("CompanyStatutoryUpdate")]
        public async Task<ActionResult> CompanyStatutoryUpdate([FromBody] CompanyStatutoryIdentityDto companyStatutoryIdentityDto)
        {
            _Logger.LogInformation(" CompanyStatutoryUpdate in controller with request{CompanyStatutoryIdentityDto}", companyStatutoryIdentityDto);
            if (companyStatutoryIdentityDto.Id == null || !ModelState.IsValid)
            {
                _Logger.LogError("CompanyStatutoryUpdate: Invalid request data for Id {Id}", companyStatutoryIdentityDto.Id);
                return BadRequest();
            }
            await _CompanyStatutoryIdentity_BL.CompanyStatutoryUpdate(companyStatutoryIdentityDto);

            _Logger.LogInformation("CompanyStatutoryUpdate: Successfully updated record for Id {Id}", companyStatutoryIdentityDto.Id);
            return NoContent();
        }


        [HttpDelete("DeleteCompanyStatutory")]
        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {
            _Logger.LogInformation(" DeleteCompanyStatutory in controller with Request{Id}", Id);
            var CompanyStatutoryToDelet = await _CompanyStatutoryIdentity_BL.DeleteCompanyStatutory(Id);

            _Logger.LogInformation(" DeleteCompanyStatutory in controller with Request{CompanyStatutoryToDelet}", CompanyStatutoryToDelet);

            return CompanyStatutoryToDelet;

        }
    }
}
