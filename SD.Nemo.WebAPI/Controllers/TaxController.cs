using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaxController : ControllerBase
    {

        private readonly ITax_BL _Tax_BL;
        public TaxController(ITax_BL Tax_BL)
        {
            _Tax_BL = Tax_BL;
        }

        //Standard Tax Deductionr  .................................x.............................................x.................................x...........................x...............................x

        [AllowAnonymous]
        [HttpPost("CreateTDSStandardDeduction")]
        public async Task<IActionResult> CreateTDSStandardDeduction([FromBody] TDSStandardDeductionDto obj_ProfessionalTaxDto)
        {
            if (obj_ProfessionalTaxDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Tax_BL.CreateTDSStandardDeduction(obj_ProfessionalTaxDto);


            if (!result.IsSuccessfulProfessionalTax)
            {

                return BadRequest(new ProfessionalTaxResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }
        [AllowAnonymous]
        [HttpGet("TDSStandardDeductionList")]
        public List<TDSStandardDeductionDto> TDSStandardDeductionList()
        {
            return _Tax_BL.TDSStandardDeductionList();
        }

        [HttpGet("TDSStandardDeductionListById")]

        public async Task<ActionResult<TDSStandardDeductionDto>> TDSStandardDeductionListById(Guid TDSStandardDeductionID)
        {
            var professionalTaxDto = await _Tax_BL.TDSStandardDeductionListById(TDSStandardDeductionID);
            if (professionalTaxDto == null)
            {
                return NotFound("invalid Id");
            }
            return (professionalTaxDto);
        }


        [HttpPut("TDSStandardDeductionUpdate")]
        public async Task<ActionResult> TDSStandardDeductionUpdate([FromBody] TDSStandardDeductionDto professionalTaxDto)
        {
            if (professionalTaxDto.TDSStandardDeductionID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Tax_BL.TDSStandardDeductionUpdate(professionalTaxDto);
            return NoContent();
        }


        [HttpGet("GetActiveStandardDeductions")]
        public async Task<IActionResult> GetActiveStandardDeductions()
        {
            var result = await _Tax_BL.GetActiveTdsStandardDeductionsAsync();
            return Ok(result);
        }


        //TDS Slabs Setting....................................x.....................................x.....................................x...................................x..............................x 

        [AllowAnonymous]
        [HttpPost("CreateTDSSlabsSetting")]
        public async Task<IActionResult> CreateTDSSlabsSetting([FromBody] TDSSlabsSettingDto obj_ProfessionalTaxDto)
        {
            if (obj_ProfessionalTaxDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Tax_BL.CreateTDSSlabsSetting(obj_ProfessionalTaxDto);


            if (!result.IsSuccessfulProfessionalTax)
            {

                return BadRequest(new ProfessionalTaxResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [AllowAnonymous]
        [HttpGet("TDSSlabsSettingList")]
        public List<TDSSlabsSettingDto> TDSSlabsSettingList()
        {
            return _Tax_BL.TDSSlabsSettingList();
        }

        [HttpGet("TDSSlabsSettingListById")]

        public async Task<ActionResult<TDSSlabsSettingDto>> TDSSlabsSettingListById(Guid TDSSlabsSettingID)
        {
            var professionalTaxDto = await _Tax_BL.TDSSlabsSettingListById(TDSSlabsSettingID);
            if (professionalTaxDto == null)
            {
                return NotFound("invalid Id");
            }
            return (professionalTaxDto);
        }


        [HttpPut("TDSSlabsSettingUpdate")]
        public async Task<ActionResult> TDSSlabsSettingUpdate([FromBody] TDSSlabsSettingDto professionalTaxDto)
        {
            if (professionalTaxDto.TDSSlabsSettingID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Tax_BL.TDSSlabsSettingUpdate(professionalTaxDto);
            return NoContent();
        }

        [HttpGet("GetEmployeeSalarySummary")]
        public async Task<IActionResult> GetEmployeeSalarySummary(Guid financialYearId)
        {
            var response = await _Tax_BL.GetEmployeeSalarySummaryAsync(financialYearId);

            if (response == null || !response.Any())
                return NotFound("No employee salary data found for this financial year.");

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("CalculateTDS")]
        public async Task<IActionResult> CalculateTDS([FromBody] List<EmployeeDetailTDSResponseDto> employees)
        {
            if (employees == null || !employees.Any())
                return BadRequest("Employee list cannot be empty");

            var result = await _Tax_BL.CalculateTDSAsync(employees);
            return Ok(result);
        }

        [HttpPost("SaveBulkTDS")]
        public async Task<IActionResult> SaveBulkTDS([FromBody] List<EmployeeTDSHeaderDto> tdsHeaders)
        {
            if (tdsHeaders == null || !tdsHeaders.Any())
                return BadRequest("No data to insert.");

            var result = await _Tax_BL.SaveBulkTDSAsync(tdsHeaders);
            return Ok(result);
        }

        [HttpGet("GetTDSByEmployee")]
        public async Task<IActionResult> GetTDSByEmployee(Guid employeeId)
        {
            var result = await _Tax_BL.GetTDSByEmployeeAsync(employeeId);
            if (result == null)
                return NotFound("No TDS data found for this employee.");
            return Ok(result);
        }
        [HttpGet("GetTDSByFinancialYear")]
        public async Task<IActionResult> GetTDSByFinancialYear(Guid financialYearId)
        {
            var result = await _Tax_BL.GetTDSByFinancialYearAsync(financialYearId);
            return Ok(result);
        }

        [HttpGet("GetCtcRevisionByEmployeeId")]
        public async Task<IActionResult> GetCtcRevisionByEmployeeId(Guid employeeId)
        {
            var result = await _Tax_BL.GetEmployeeCtcByEmployeeIdAsync(employeeId);

            if (result == null || !result.Any())
                return NotFound("No CTC records found.");

            return Ok(result);
        }

        [HttpGet("TDSCalculatedfinancialyears")]
        public async Task<IActionResult> TDSCalculatedfinancialyears()
        {
            return Ok(await _Tax_BL.GetDistinctFinancialYearsAsync());
        }



        //ProfessionalTax ..................................x.................................................x............................x..........................x..........................x
        [HttpPost("CreateProfessionalTax")]
        public async Task<IActionResult> CreateProfessionalTax([FromBody] ProfessionalTaxDto obj_ProfessionalTaxDto)
        {
            if (obj_ProfessionalTaxDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Tax_BL.CreateProfessionalTax(obj_ProfessionalTaxDto);


            if (!result.IsSuccessfulProfessionalTax)
            {

                return BadRequest(new ProfessionalTaxResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ProfessionalTaxList")]
        public List<ProfessionalTaxDto> ProfessionalTaxList()
        {
            return _Tax_BL.ProfessionalTaxList();
        }

        [HttpGet("ProfessionalTaxById")]

        public async Task<ActionResult<ProfessionalTaxDto>> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {
            var professionalTaxDto = await _Tax_BL.ProfessionalTaxById(guidprofessionalTaxId);
            if (professionalTaxDto == null)
            {
                return NotFound("invalid Id");
            }
            return (professionalTaxDto);
        }


        [HttpPut("ProfessionalTaxUpdate")]
        public async Task<ActionResult> ProfessionalTaxUpdate([FromBody] ProfessionalTaxDto professionalTaxDto)
        {
            if (professionalTaxDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Tax_BL.ProfessionalTaxUpdate(professionalTaxDto);
            return NoContent();
        }


        [HttpDelete("DeleteProfessionalTax")]
        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            var professionalTaxToDelet = await _Tax_BL.DeleteProfessionalTax(guidprofessionalTaxId);

            return professionalTaxToDelet;

        }



        /////...............x.................................x.....................................x..................................x



        [HttpPost("CreateProfessionalTaxSlab")]
        public async Task<IActionResult> CreateProfessionalTaxSlab([FromBody] ProfessionalTaxSlabDto obj_ProfessionalTaxSlab)
        {
            if (obj_ProfessionalTaxSlab == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Tax_BL.CreateProfessionalTaxSlab(obj_ProfessionalTaxSlab);


            if (!result.IsSuccessfulProfessionalTaxSlab)
            {

                return BadRequest(new ProfessionalTaxSlabResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ProfessionalTaxSlabList")]
        public List<ProfessionalTaxSlabDto> ProfessionalTaxSlabList()
        {
            return _Tax_BL.ProfessionalTaxSlabList();
        }

        [HttpGet("ProfessionalTaxSlabById")]

        public async Task<ActionResult<ProfessionalTaxSlabDto>> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabDto = await _Tax_BL.ProfessionalTaxSlabById(guidprofessionalTaxSlabId);
            if (professionalTaxSlabDto == null)
            {
                return NotFound("invalid Id");
            }
            return (professionalTaxSlabDto);
        }


        [HttpPut("ProfessionalTaxSlabUpdate")]
        public async Task<ActionResult> ProfessionalTaxSlabUpdate([FromBody] ProfessionalTaxSlabDto professionalTaxSlabDto)
        {
            if (professionalTaxSlabDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Tax_BL.ProfessionalTaxSlabUpdate(professionalTaxSlabDto);
            return NoContent();
        }


        [HttpDelete("DeleteProfessionalTaxSlab")]
        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabToDelet = await _Tax_BL.DeleteProfessionalTaxSlab(guidprofessionalTaxSlabId);

            return professionalTaxSlabToDelet;

        }




    }
}
