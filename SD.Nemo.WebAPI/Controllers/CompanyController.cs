using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using AutoMapper;
using SD.Nemo.BAL;
using Microsoft.AspNetCore.Authorization;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {

        private readonly ICompanyService_BL _companyService_BL;
        public CompanyController(ICompanyService_BL companyService_BL)
        {
            _companyService_BL = companyService_BL;
        }

        [HttpPost("CreateCompany")]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyRequestDto obj_CompanyRequestDto)
        {
            if (obj_CompanyRequestDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _companyService_BL.CreateCompany(obj_CompanyRequestDto);


            if (!result.IsSuccessfulCompanyCreate) 
            {
                return StatusCode(500, new CompanyResponseDto { Errors = result.Errors });
               // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }

           

        }

        [HttpGet("CompanyList")]
        public List<CompanyResponseFiledDto> CompanyList()
        {
            return _companyService_BL.CompanyList();
        }

        [HttpGet("CompanyById")]

        public async Task<ActionResult<CompanyResponseFiledDto>> CompanyById(Guid guidCompanyId)
        {
            var CompanyResponseFiledDto = await _companyService_BL.CompanyById(guidCompanyId);
            if (CompanyResponseFiledDto == null)
            {
                return NotFound("invalid Id");
            }
            return (CompanyResponseFiledDto);
        }


        [HttpPut("CompanyUpdate")]
        public async Task<ActionResult> CompanyUpdate([FromBody] CompanyRequestDto companyRequestDto)
        {
            if (companyRequestDto.CompanyId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _companyService_BL.CompanyUpdate(companyRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteCompany")]
        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            var CompanyToDelet = await _companyService_BL.DeleteCompany(guidCompanyId);

            return CompanyToDelet;

        }



    }
}