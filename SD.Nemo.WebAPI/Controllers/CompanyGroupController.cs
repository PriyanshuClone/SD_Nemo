using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyGroupController : ControllerBase
    {


        private readonly ICompanyGroup_BL _CompanyGroup_BL;
        public CompanyGroupController(ICompanyGroup_BL CompanyGroup_BL)
        {
            _CompanyGroup_BL = CompanyGroup_BL;
        }

        [HttpPost("CreateCompanyGroup")]
        public async Task<IActionResult> CreateCompanyGroup([FromBody] CompanyGroupDto obj_CompanyGroupDto)
        {
            if (obj_CompanyGroupDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyGroup_BL.CreateCompanyGroup(obj_CompanyGroupDto);


            if (!result.IsSuccessfulCompanyGroup)
            {
                return StatusCode(500, new CompanyGroupResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("CompanyGroupList")]
        public List<CompanyGroupDto> CompanyGroupList()
        {
            return _CompanyGroup_BL.CompanyGroupList();
        }

        [HttpGet("CompanyGroupById")]

        public async Task<ActionResult<CompanyGroupDto>> CompanyGroupById(Guid guidCompanyGroupId)
        {
            var companyGroupDto = await _CompanyGroup_BL.CompanyGroupById(guidCompanyGroupId);
            if (companyGroupDto == null)
            {
                return NotFound("invalid Id");
            }
            return (companyGroupDto);
        }


        [HttpPut("CompanyGroupUpdate")]
        public async Task<ActionResult> CompanyGroupUpdate([FromBody] CompanyGroupDto companyGroupDto)
        {
            if (companyGroupDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyGroup_BL.CompanyGroupUpdate(companyGroupDto);
            return NoContent();
        }


        [HttpDelete("DeleteCompanyGroup")]
        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            var CompanyToDelet = await _CompanyGroup_BL.DeleteCompanyGroup(guidCompanyGroupId);

            return CompanyToDelet;

        }

    }
}
