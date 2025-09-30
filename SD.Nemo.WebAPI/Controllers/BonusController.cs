using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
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





        [HttpGet("BonusEmployeeEligibiltyList")]
        public List<EmployeeEligibiltyDetailReponseDto> BonusEmployeeEligibiltyList(Guid BranchID, Guid FinancialYearID)
        {
            return _bonus_BL.BonusEmployeeEligibiltyList(BranchID, FinancialYearID);
        }


        [HttpGet("BonusEmployeeEligibiltyById")]

        public async Task<ActionResult<EmployeeEligibiltyDetailReponseDto>> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {
            var bonus = await _bonus_BL.BonusEmployeeEligibiltyById(BonusEligibiltyDetailId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpGet("BonusCalculationDetailOFEmployee")]
        public async Task<IActionResult> BonusCalculationDetailOFEmployee(Guid employeeEligibilityDetailId)
        {
            var result = await _bonus_BL.BonusCalculationDetailOFEmployee(employeeEligibilityDetailId);
            if (result == null || !result.Any())
            {
                return NotFound("No bonus records found for the given Employee Eligibility ID.");
            }

            return Ok(result);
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

                var employees = await _bonus_BL.GetEmployeeDetails(BonusParameterId, financialYearId, companyBranchId, startYear, startMonth, endYear, endMonth);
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



        //templrary comment---ok----
        //[HttpGet("EmployeeEligibiltyByFinancialYearId")]
        //public List<EmployeeEligibiltyDetailDto> EmployeeEligibiltyByFinancialYearId(Guid financialYearId)
        //{
        //    return _bonus_BL.EmployeeEligibiltyByFinancialYearId(financialYearId);
        //}

        //------------------------- important code ----------------------------------------------------------------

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




        //[HttpGet("GetFixedSalary")]
        //public async Task<IActionResult> GetFixedSalary(Guid employeeId, int year, int month)
        //{
        //    try
        //    {
        //        var result = await _bonus_BL.GetEmployeeDetailFixedSalaryAsync(employeeId, year, month);
        //        return Ok(new { StatusCode = 200, Data = result });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            StatusCode = 500,
        //            Error = ex.Message
        //        });
        //    }
        //}


        //[HttpGet("GetDynamicSalary")]
        //public async Task<IActionResult> GetDynamicSalary(Guid employeeId, int year, int month)
        //{
        //    try
        //    {
        //        var result = await _bonus_BL.GetEmployeeDetaildynamicSalaryAsync(employeeId, year, month);
        //        return Ok(new { StatusCode = 200, Data = result });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            StatusCode = 500,
        //            Error = ex.Message
        //        });
        //    }
        //}

        //------------------------- important code  end----------------------------------------------------------------

        //-------------------------Bonus Freezing ---------------------------------------------------------------------


        [HttpGet("DistinctMonthPairsByFinancialYear")]
        public async Task<IActionResult> GetDistinctMonthPairsByFinancialYear(Guid financialYearId)
        {
            var result = await _bonus_BL.GetMonthPairsByFinancialYearAsync(financialYearId);

            if (result == null || result.Count == 0)
                return NotFound("No month pairs found for this Financial Year ID");

            return Ok(result); // returns JSON like: [{ "startMonth": "March", "endMonth": "February" }]
        }



        [HttpGet("GetPayHeadByBranch")]
        public async Task<IActionResult> GetPayHeadByBranch(Guid branchId)
        {
            var payHead = await _bonus_BL.GetBonusPayHeadByBranchAsync(branchId);

            if (payHead == null)
                return NotFound("Pay head not found");

            return Ok(payHead); 
        }




        [HttpPost("CreateBonusFreezing")]
        public async Task<IActionResult> CreateBonusFreezing([FromBody] BonusFreezingDto obj_BonusFreezingDto)
        {
            if (obj_BonusFreezingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusFreezing(obj_BonusFreezingDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [AllowAnonymous]
        [HttpGet("BonusFreezingList")]
        public List<BonusFreezingDto> BonusFreezingList()
        {
            return _bonus_BL.BonusFreezingList();
        }



        [HttpGet("BonusFreezingById")]

        public async Task<ActionResult<BonusFreezingDto>> BonusFreezingById(Guid bonuFreezingID)
        {
            var bonus = await _bonus_BL.BonusFreezingById(bonuFreezingID);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusFreezingUpdate")]
        public async Task<ActionResult> BonusFreezingUpdate([FromBody] BonusFreezingDto bonusFreezingDto)
        {
            if (bonusFreezingDto.BonusFreezingId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusFreezingUpdate(bonusFreezingDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusFreezing")]
        public async Task<bool> DeleteBonusFreezing(Guid bonuFreezingID)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusFreezing(bonuFreezingID);

            return bonusToDelet;

        }




        // Bonus Reprt ---------------------------------------------------------------------------

        [HttpGet("DepartmentBonusReport")]
        public IActionResult GetDepartmentBonusReport()
        {
            var result = _bonus_BL.GetDepartmentBonusReport();
            if (result == null || !result.Any())
                return NotFound("No bonus data found.");

            return Ok(result);
        }



        //Bonus Disbursment----------------------x----------------------x------------------------------------x-----------------------------------------x---------------------------------x--------------------------x-

        [HttpGet("GetBonusFreezingByBranchAndYear")]
        public async Task<IActionResult> GetBonusFreezingByBranchAndYear(Guid branchId, Guid financialYearId)
        {
            var result = await _bonus_BL.GetBonusFreezingsByBranchAndYearAsync(branchId, financialYearId);

            if (result == null || !result.Any())
                return NotFound("No bonus freezing data found for this branch and financial year.");

            return Ok(result);
        }



        [HttpPost("CreateBonusDisbursement")]
        public async Task<IActionResult> CreateBonusDisbursement([FromBody] BonusDisbursementDto obj_BonusDisbursementDto)
        {
            if (obj_BonusDisbursementDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusDisbursement(obj_BonusDisbursementDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusDisbursementList")]
        public List<BonusDisbursementFieldResponseDto> BonusDisbursementList()
        {
            return _bonus_BL.BonusDisbursementList();
        }

        [HttpGet("BonusDisbursementById")]

        public async Task<ActionResult<BonusDisbursementFieldResponseDto>> BonusDisbursementById(Guid BonusDisbursementId)
        {
            var bonus = await _bonus_BL.BonusDisbursementById(BonusDisbursementId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusDisbursementUpdate")]
        public async Task<ActionResult> BonusDisbursementUpdate([FromBody] BonusDisbursementDto bonusDisbursementDto)
        {
            if (bonusDisbursementDto.BonusDisbursementId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusDisbursementUpdate(bonusDisbursementDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusDisbursement")]
        public async Task<bool> DeleteBonusDisbursement(Guid BonusDisbursementId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusDisbursement(BonusDisbursementId);

            return bonusToDelet;

        }



        [HttpGet("GetDisbursementByMonthAndYear")]
        public async Task<IActionResult> GetDisbursementByMonthAndYear(string disbursementMonth, Guid utilityFinancialYearId, Guid BranchID)
        {
            var result = await _bonus_BL.GetDisbursementDataAsync(disbursementMonth, utilityFinancialYearId, BranchID);
            return Ok(result);
        }







        [HttpPost("BonusReport")]
        public async Task<IActionResult> GetBonusReport(Guid financialYearId, Guid branchId)
        {
            var report = await _bonus_BL.GetBonusReport(financialYearId, branchId);
            return Ok(report);
        }



        [HttpGet("GetEmployeeBonusReport")]
        public async Task<IActionResult> GetEmployeeBonusReport(
    Guid financialYearId, Guid branchId, Guid? departmentId = null, Guid? designationId = null)
        {
            var result = await _bonus_BL.GetEmployeeBonusReport(financialYearId, branchId, departmentId, designationId);
            return Ok(result);
        }









    }







}

