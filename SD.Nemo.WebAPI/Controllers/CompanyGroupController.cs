using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using System.Web.Http.Results;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyGroupController : ControllerBase
    {


        private readonly ICompanyGroup_BL _CompanyGroup_BL;
        private readonly ILogger<CompanyGroupController> _logger;
        public CompanyGroupController(ICompanyGroup_BL CompanyGroup_BL, ILogger<CompanyGroupController> logger)
        {
            _CompanyGroup_BL = CompanyGroup_BL;
            _logger = logger;
        }


        [AllowAnonymous]
        [HttpPost("CreateCompanyGroup")]
        public async Task<IActionResult> CreateCompanyGroup([FromBody] CompanyGroupDto obj_CompanyGroupDto)
        {
            _logger.LogInformation("CreateCompanyGroup in controller  called with request: {@Request}", obj_CompanyGroupDto);

            if (obj_CompanyGroupDto == null || !ModelState.IsValid)
                return BadRequest();

            _logger.LogInformation("Calling business layer to create a new company group.");
            var result = await _CompanyGroup_BL.CreateCompanyGroup(obj_CompanyGroupDto);


            if (!result.IsSuccessfulCompanyGroup)
            {

                _logger.LogError("Failed to create company group. Errors: {@Errors}", result.Errors);
                return StatusCode(500, new CompanyGroupResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                _logger.LogInformation("Company group created successfully with response: {@Response}", result);
                return StatusCode(200);
            }

        }


        [HttpGet("CompanyGroupList")]
        public List<CompanyGroupDto> CompanyGroupList()
        {
            _logger.LogInformation("CompanyGroupList in controller  GET method called....");

            _logger.LogInformation("CompanyGroupList layer to create a new company group.");
            var result = _CompanyGroup_BL.CompanyGroupList();

            if (result != null && result.Any())
            {
                _logger.LogInformation("CompanyGroupList fetched successfully. Response: {@Response}", result);
            }
            else
            {
                _logger.LogWarning("CompanyGroupList fetched successfully but no data found.");
            }

            return result;
        }

        //[HttpGet("CompanyGroupList")]
        //public List<CompanyGroupDto> CompanyGroupList()
        //{
        //   
        //    var result= _CompanyGroup_BL.CompanyGroupList();
        //    return result;
        //}

        [HttpGet("CompanyGroupById")]

        public async Task<ActionResult<CompanyGroupDto>> CompanyGroupById(Guid guidCompanyGroupId)
        {
            _logger.LogInformation("CompanyGroupById in controller  GET method called..{guidCompanyGroupId}", guidCompanyGroupId);

            _logger.LogInformation("CompanyGroupById layer to create a new company group.");
            var companyGroupDto = await _CompanyGroup_BL.CompanyGroupById(guidCompanyGroupId);

            if (companyGroupDto == null)
            {
                _logger.LogError("Failed to get CompanyGroupById{@companyGroupDto}", companyGroupDto);
                return NotFound("invalid Id");
            }

            _logger.LogInformation("CompanyGroupById fetched data successfully with response: {@Response}", companyGroupDto);
           
            return (companyGroupDto);
        }


        [HttpPut("CompanyGroupUpdate")]
        public async Task<ActionResult> CompanyGroupUpdate([FromBody] CompanyGroupDto companyGroupDto)
        {
            _logger.LogInformation("CompanyGroupUpdate in controller  put method called with request..{companyGroupDto}", companyGroupDto);
            if (companyGroupDto.Id == null || !ModelState.IsValid)
            {
                _logger.LogError("failed to put CompanyGroupUpdate{companyGroupDto}", companyGroupDto);
                return BadRequest();
            }

            _logger.LogInformation("called CompanyGroupUpdate Bal  ....");
            await _CompanyGroup_BL.CompanyGroupUpdate(companyGroupDto);

            _logger.LogInformation("CompanyGroupUpdate successfully completed....");
            return NoContent();
        }


        [HttpDelete("DeleteCompanyGroup")]
        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            _logger.LogInformation("DeleteCompanyGroup in controller{guidCompanyGroupId}", guidCompanyGroupId);

            _logger.LogInformation("DeleteCompanyGroup called method in BAl..");
            var CompanyToDelet = await _CompanyGroup_BL.DeleteCompanyGroup(guidCompanyGroupId);

            _logger.LogInformation("successfully delete  in controller{CompanyToDelet}", CompanyToDelet);
            return CompanyToDelet;

        }

    }
}
