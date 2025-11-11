using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyTaxDeductorController : ControllerBase 
    {

        private readonly ICompanyTaxDeductor_BL _CompanyTaxDeductor_BL;
        private readonly ILogger<CompanyTaxDeductorController> _Logger;
        public CompanyTaxDeductorController(ICompanyTaxDeductor_BL CompanyTaxDeductor_BL , ILogger<CompanyTaxDeductorController> logger)
        {
            _CompanyTaxDeductor_BL = CompanyTaxDeductor_BL;
            _Logger = logger;
        }


        [HttpPost("CreatCompanyTaxDeductor")]
        public async Task<IActionResult> CreatCompanyTaxDeductor([FromBody] CompanyTaxDeductorDto obj_CompanyTaxDeductorDto)
        {
            _Logger.LogInformation("CreatCompanyTaxDeductor in controller with Request{CompanyTaxDeductorDto}", obj_CompanyTaxDeductorDto);
            if (obj_CompanyTaxDeductorDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CompanyTaxDeductor_BL.CreatCompanyTaxDeductor(obj_CompanyTaxDeductorDto);


            if (!result.IsSuccessfulCompanyTaxDeductor)
            {
                _Logger.LogInformation("failed to create data {result.Errors}", result.Errors);
                return BadRequest(new CompanyTaxDeductorResponseDto { Errors = result.Errors });
            }

            _Logger.LogInformation("CreatCompanyTaxDeductor in controller with Response{result}", result);

            return Ok(result);

            //return StatusCode(200);

        }

        [HttpGet("CompanyTaxDeductorList")]
        public List<CompanyTaxDeductorDto> CompanyTaxDeductorList(Guid branchID)
        {
            _Logger.LogInformation("CompanyTaxDeductorList in controller start here..");
            var result= _CompanyTaxDeductor_BL.CompanyTaxDeductorList(branchID);

            _Logger.LogInformation("CompanyTaxDeductorList in controller end here with Response {result}..", result);

            return result;
        }

        [HttpGet("CompanyTaxDeductorById")]

        public async Task<ActionResult<CompanyTaxDeductorDto>> CompanyTaxDeductorById(Guid guidCompanyTaxDeductorId)
        {
            _Logger.LogInformation("CompanyTaxDeductorById in controller with Request{guidCompanyTaxDeductorId} ", guidCompanyTaxDeductorId);
            var companyTaxDeductorDto = await _CompanyTaxDeductor_BL.CompanyTaxDeductorById(guidCompanyTaxDeductorId);
            if (companyTaxDeductorDto == null)
            {
                _Logger.LogError("failed to fetch data{companyTaxDeductorDto}", guidCompanyTaxDeductorId);
                return NotFound("invalid Id");
            }


            _Logger.LogInformation("CompanyTaxDeductorById in controller with response{companyTaxDeductorDto} ", companyTaxDeductorDto);

            return (companyTaxDeductorDto);
        }


        [HttpPut("CompanyTaxDeductorUpdate")]
        public async Task<ActionResult> CompanyTaxDeductorUpdate([FromBody] CompanyTaxDeductorDto companyTaxDeductorDto)
        {
            _Logger.LogInformation("CompanyTaxDeductorUpdate in controller Request here{CompanyTaxDeductorDto}..", companyTaxDeductorDto);
            if (companyTaxDeductorDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CompanyTaxDeductor_BL.CompanyTaxDeductorUpdate(companyTaxDeductorDto);

            _Logger.LogInformation("Successfully update data  CompanyTaxDeductorUpdate in controller  ...");

            return NoContent();
        }


        [HttpDelete("DeleteTaxDeductorCompany")]
        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyTaxDeductorId)
        {
            _Logger.LogInformation(" DeleteTaxDeductorCompany in controller with Request{guidCompanyTaxDeductorId}", guidCompanyTaxDeductorId);
            var CompanyTaxDeductorToDelet = await _CompanyTaxDeductor_BL.DeleteTaxDeductorCompany(guidCompanyTaxDeductorId);

            _Logger.LogInformation(" DeleteTaxDeductorCompany in controller with Response{CompanyTaxDeductorToDelet}", CompanyTaxDeductorToDelet);

            return CompanyTaxDeductorToDelet;

        }



    }
}

