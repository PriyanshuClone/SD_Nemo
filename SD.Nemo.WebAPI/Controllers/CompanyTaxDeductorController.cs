using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyTaxDeductorController : ControllerBase 
    {

        private readonly ICompanyTaxDeductor_BL _CompanyTaxDeductor_BL;
        public CompanyTaxDeductorController(ICompanyTaxDeductor_BL CompanyTaxDeductor_BL)
        {
            _CompanyTaxDeductor_BL = CompanyTaxDeductor_BL;
        }


        [HttpPost("CreatCompanyTaxDeductor")]
        public async Task<IActionResult> CreatCompanyTaxDeductor([FromBody] CompanyTaxDeductorDto obj_CompanyTaxDeductorDto)
        {
            if (obj_CompanyTaxDeductorDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyTaxDeductor_BL.CreatCompanyTaxDeductor(obj_CompanyTaxDeductorDto);


            if (!result.IsSuccessfulCompanyTaxDeductor)
            {

                return BadRequest(new CompanyTaxDeductorResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("CompanyTaxDeductorList")]
        public List<CompanyTaxDeductorDto> CompanyTaxDeductorList()
        {
            return _CompanyTaxDeductor_BL.CompanyTaxDeductorList();
        }

        [HttpGet("CompanyTaxDeductorById")]

        public async Task<ActionResult<CompanyTaxDeductorDto>> CompanyTaxDeductorById(Guid guidCompanyTaxDeductorId)
        {
            var companyTaxDeductorDto = await _CompanyTaxDeductor_BL.CompanyTaxDeductorById(guidCompanyTaxDeductorId);
            if (companyTaxDeductorDto == null)
            {
                return NotFound("invalid Id");
            }
            return (companyTaxDeductorDto);
        }


        [HttpPut("CompanyTaxDeductorUpdate")]
        public async Task<ActionResult> CompanyTaxDeductorUpdate([FromBody] CompanyTaxDeductorDto companyTaxDeductorDto)
        {
            if (companyTaxDeductorDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyTaxDeductor_BL.CompanyTaxDeductorUpdate(companyTaxDeductorDto);
            return NoContent();
        }


        [HttpDelete("DeleteTaxDeductorCompany")]
        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyTaxDeductorId)
        {
            var CompanyTaxDeductorToDelet = await _CompanyTaxDeductor_BL.DeleteTaxDeductorCompany(guidCompanyTaxDeductorId);

            return CompanyTaxDeductorToDelet;

        }



    }
}

