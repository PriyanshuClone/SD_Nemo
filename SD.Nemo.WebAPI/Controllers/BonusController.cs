using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BonusController : ControllerBase
    {
        private readonly IBonus_BL _bonus_BL;
        public BonusController(IBonus_BL Bonus_BL)
        {
            _bonus_BL = Bonus_BL;
        }



        [HttpPost("CreateBonusParameter")]
        public async Task<IActionResult> CreateBonusParameter([FromBody] BonusParameterDto obj_BonusParameterDto)
        {
            if (obj_BonusParameterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusParameter(obj_BonusParameterDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusParameterList")]
        public List<BonusParameterFieldDto> BonusParameterList()
        {
            return _bonus_BL.BonusParameterList();
        }

        [HttpGet("BonusParameterById")]

        public async Task<ActionResult<BonusParameterFieldDto>> BonusParameterById(Guid guidBonusParameterId)
        {
            var bonus = await _bonus_BL.BonusParameterById(guidBonusParameterId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusParameterUpdate")]
        public async Task<ActionResult> BonusParameterUpdate([FromBody] BonusParameterDto bonusParameterDto)
        {
            if (bonusParameterDto.BonusParameterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusParameterUpdate(bonusParameterDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusParameter")]
        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusParameter(guidBonusParameterId);

            return bonusToDelet;

        }





      



        //Employee Eligible For Bonus...........................x.................................x.................................x...................x


        [HttpPost("CreateBonusEmployeeEligibilty")]
        public async Task<IActionResult> CreateBonusEmployeeEligibilty([FromBody] EmployeeEligibiltyDetailDto obj_EmployeeEligibiltyDetailDto)
        {
            if (obj_EmployeeEligibiltyDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusEmployeeEligibilty(obj_EmployeeEligibiltyDetailDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("GetBonusEmployeeEligibiltyList")]
        public List<EmployeeBonusEligibiltyRequestDto> GetBonusEmployeeEligibiltyList()
        {
            return _bonus_BL.GetBonusEmployeeEligibiltyList();
        }

        [HttpGet("BonusEmployeeEligibiltyList")]
        public List<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyList()
        {
            return _bonus_BL.BonusEmployeeEligibiltyList();
        }

        [HttpGet("BonusEmployeeEligibiltyById")]

        public async Task<ActionResult<EmployeeEligibiltyDetailDto>> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {
            var bonus = await _bonus_BL.BonusEmployeeEligibiltyById(BonusEligibiltyDetailId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusEmployeeEligibiltyUpdate")]
        public async Task<ActionResult> BonusEmployeeEligibiltyUpdate([FromBody] EmployeeEligibiltyDetailDto employeeEligibiltyDetailDto)
        {
            if (employeeEligibiltyDetailDto.BonusRuleId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusEmployeeEligibiltyUpdate(employeeEligibiltyDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusEmployeeEligibilty")]
        public async Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusEmployeeEligibilty(BonusEligibiltyDetailId);

            return bonusToDelet;

        }



        [HttpGet("GetEmployeeDetails")]
        public async Task<IActionResult> GetEmployeeDetails(
         [FromQuery] Guid BonusParameterId,
        [FromQuery] Guid financialYearId,
        [FromQuery] Guid companyBranchId,
        [FromQuery] int startYear,
        [FromQuery] int startMonth,
        [FromQuery] int endYear,
        [FromQuery] int endMonth)
        {
            try
            {
                if (companyBranchId == null)
                    return BadRequest("Invalid ID.");

                var employees = await _bonus_BL.GetEmployeeDetails(BonusParameterId, financialYearId,companyBranchId, startYear, startMonth, endYear, endMonth);
                return Ok(new { StatusCode = 200, Data = employees });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Error = new
                    {
                        Message = "An unexpected error occurred. Please contact support.",
                        DetailedError = ex.Message
                    }
                });
            }
        }


        //BONUS CALCULATION...........................X....................X............................X.......................X...........................X........................X


        [HttpPost]
        [Route("CreateBonusEmployeeEligibiltyBulk")]
        public async Task<IActionResult> CreateBonusEmployeeEligibiltyBulk([FromBody] List<EmployeeEligibiltyDetailDto> employeeEligibiltyDetailDtos)
        {
            var response = await _bonus_BL.CreateBonusEmployeeEligibiltyBulk(employeeEligibiltyDetailDtos);

            if (response.IsSuccessfulBonusRule)
            {
                return Ok(response);
            }
            return BadRequest(response.Errors);
        }



        //[HttpGet("range/{financialYearId}")]
        //public IActionResult GetYearMonthRange(Guid financialYearId)
        //{
        //    try
        //    {
        //        var result = _bonus_BL.GetFormattedYearMonthRange(financialYearId);
        //        return Ok(result);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        [HttpGet("range/{financialYearId}")]
        public IActionResult GetYearMonthRange(Guid financialYearId)
        {
            try
            {
                var result = _bonus_BL.GetFormattedYearMonthRange(financialYearId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        ////[HttpGet("range/employees/{financialYearId}")]
        ////public async Task<IActionResult> GetEmployeeSalaries(Guid financialYearId)
        ////{
        ////    try
        ////    {
        ////        var result = await _bonus_BL.GetFormattedYearMonthRangeAsync(financialYearId);
        ////        return Ok(result);
        ////    }
        ////    catch (KeyNotFoundException ex)
        ////    {
        ////        return NotFound(ex.Message);
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        return StatusCode(500, $"Internal server error: {ex.Message}");
        ////    }
        ////}


        [HttpGet("GetFixedSalary")]
        public async Task<IActionResult> GetFixedSalary(Guid employeeId, int year, int month)
        {
            try
            {
                var result = await _bonus_BL.GetEmployeeDetailFixedSalaryAsync(employeeId, year, month);
                return Ok(new { StatusCode = 200, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Error = ex.Message
                });
            }
        }





        [HttpGet("EmployeeEligibiltyByFinancialYearId")]
        public List<EmployeeEligibiltyDetailDto> EmployeeEligibiltyByFinancialYearId(Guid financialYearId)
        {
            return _bonus_BL.EmployeeEligibiltyByFinancialYearId(financialYearId);
        }




        [HttpGet("GetDynamicSalary")]
        public async Task<IActionResult> GetDynamicSalary(Guid employeeId, int year, int month)
        {
            try
            {
                var result = await _bonus_BL.GetEmployeeDetaildynamicSalaryAsync(employeeId, year, month);
                return Ok(new { StatusCode = 200, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Error = ex.Message
                });
            }
        }






    }







}

