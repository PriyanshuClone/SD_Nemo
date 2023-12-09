using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyStatutoryIdentityController : ControllerBase
    {

        private readonly ICompanyStatutoryIdentity_BL _CompanyStatutoryIdentity_BL;
        public CompanyStatutoryIdentityController(ICompanyStatutoryIdentity_BL companyStatutoryIdentity_BL)
        {
            _CompanyStatutoryIdentity_BL = companyStatutoryIdentity_BL;
        }

        [HttpPost("CreateCompanyStatutoryIdentity")]
        public async Task<IActionResult> CreateCompanyStatutoryIdentity([FromBody] CompanyStatutoryIdentityDto obj_CompanyStatutoryIdentityDto)
        {
            if (obj_CompanyStatutoryIdentityDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyStatutoryIdentity_BL.CreateCompanyStatutoryIdentity(obj_CompanyStatutoryIdentityDto);


            if (!result.IsSuccessfulCompanyStatutory)
            {

                return BadRequest(new CompanyStatutoryIdentityResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("CompanyStatutoryList")]
        public List<CompanyStatutoryIdentityDto> CompanyStatutoryList()
        {
            return _CompanyStatutoryIdentity_BL.CompanyStatutoryList();
        }



        [HttpGet("CompanyStatutoryListByCompanyBranchId")]
        public List<CompanyStatutoryIdentityDto> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            return _CompanyStatutoryIdentity_BL.CompanyStatutoryListByCompanyBranchId(CompanyBranchId);
        }


        [HttpGet("CompanyStatutoryById")]

        public async Task<ActionResult<CompanyStatutoryIdentityDto>> CompanyStatutoryById(Guid Id)
        {
            var CompanyStatutoryIdentityDto = await _CompanyStatutoryIdentity_BL.CompanyStatutoryById(Id);
            if (CompanyStatutoryIdentityDto == null)
            {
                return NotFound("invalid Id");
            }
            return (CompanyStatutoryIdentityDto);
        }


        [HttpPut("CompanyStatutoryUpdate")]
        public async Task<ActionResult> CompanyStatutoryUpdate([FromBody] CompanyStatutoryIdentityDto companyStatutoryIdentityDto)
        {
            if (companyStatutoryIdentityDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyStatutoryIdentity_BL.CompanyStatutoryUpdate(companyStatutoryIdentityDto);
            return NoContent();
        }


        [HttpDelete("DeleteCompanyStatutory")]
        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {
            var CompanyStatutoryToDelet = await _CompanyStatutoryIdentity_BL.DeleteCompanyStatutory(Id);

            return CompanyStatutoryToDelet;

        }
    }
}
