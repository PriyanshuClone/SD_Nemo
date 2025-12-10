using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using Serilog;
using System.Linq;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryController : ControllerBase
    {
        private readonly ISalary_BL _Salary_BL;
        public SalaryController(ISalary_BL Salary_BL)
        {
            _Salary_BL = Salary_BL;
        }


        [HttpGet("SalaryEmployeeDetailList")]
        public async Task<List<SalaryEmployeeDetailsFieldDto>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year)
        {
            return await _Salary_BL.SalaryEmployeeDetailList(guidEmployeeId, EmployeeCode, AttendanceMonth, Year);
        }





        [HttpPost("CreateSalary")]
        public async Task<IActionResult> CreateSalary([FromBody] SalaryDto obj_SalaryDto)
        {
            if (obj_SalaryDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Salary_BL.CreateSalary(obj_SalaryDto);


            if (!result.IsSuccessSalaryResponse)
            {

                return BadRequest(new SalaryResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("SalaryByMonth")]

        public async Task<ActionResult<SalaryFieldResponseDto>> SalaryByMonth(string Month)
        {
            var salaryByMonth = await _Salary_BL.SalaryByMonth(Month);
            if (salaryByMonth == null)
            {
                return NotFound("invalid Month");
            }
            return (salaryByMonth);
        }



        [HttpGet("SalaryList")]
        public async Task<List<SalaryFieldResponseDto>> SalaryList(Guid? branchId, string? month, string? year)
        {
            return await _Salary_BL.SalaryList(branchId, month, year);
        }





        [HttpGet("SalaryById")]

        public async Task<ActionResult<SalaryFieldResponseDto>> SalaryById(Guid guidSalaryId)
        {
            var salaryById = await _Salary_BL.SalaryById(guidSalaryId);
            if (salaryById == null)
            {
                return NotFound("invalid Id");
            }
            return (salaryById);
        }


        [HttpPut("SalaryUpdate")]
        public async Task<ActionResult> SalaryUpdate([FromBody] SalaryUpdateDto salaryUpdateDto)
        {

            foreach (var Salarydetail in salaryUpdateDto.SalaryDetailDtos)
            {

                if (salaryUpdateDto.SalaryID == null && Salarydetail.SalaryDetailId == null && salaryUpdateDto.EmployeeAttendanceDto.EmployeeAttendanceId == null || !ModelState.IsValid)
                {
                    return BadRequest();
                }

            }
            await _Salary_BL.SalaryUpdate(salaryUpdateDto);
            return NoContent();
        }


        [HttpDelete("DeleteSalary")]
        public async Task<bool> DeleteSalary(Guid guidSalaryId)
        {
            var salaryToDelet = await _Salary_BL.DeleteSalary(guidSalaryId);

            return salaryToDelet;

        }


        //[HttpGet("SalaryPaySlipList")]
        //public List<SalaryFieldResponseDto> SalaryPaySlipList()
        //{
        //    return _Salary_BL.SalaryPaySlipList();
        //}


        [HttpGet("SalaryPaySlipList")]
        public async Task<IActionResult> SalaryPaySlipList(Guid employeeId, string month, string salaryYear)
        {
            var result = await _Salary_BL.SalaryPaySlipList(employeeId, month, salaryYear);
            if (result == null || !result.Any())
                return NotFound("No salary data found.");
            return Ok(result);
        }



        //[HttpGet("SalaryBulkList")]
        //public async Task<List<SalaryEmployeeDetailsFieldDto>> SalaryBulkList(Guid BranchID, Guid DepartmetId , Guid DesignationID , string AttendanceMonth)
        //{
        //    return await _Salary_BL.SalaryBulkList(BranchID, DepartmetId, DesignationID, AttendanceMonth);
        //}



        [HttpGet("SalaryBulkList")]
        public async Task<List<SalaryEmployeeDetailsFieldDto>> SalaryBulkList(Guid? BranchID, Guid? DepartmetId, Guid? DesignationID, string AttendanceMonth, string AttendanceYear)
        {
            return await _Salary_BL.SalaryBulkList(BranchID, DepartmetId, DesignationID, AttendanceMonth, AttendanceYear);
        }



        [HttpPost("CreateBulkSalary")]
        public async Task<IActionResult> CreateBulkSalary([FromBody] SalaryBulkDto obj_SalaryBulkDto)
        {
            Log.Information("Entering CreateBulkSalary in Controller with request: {@SalaryBulkDto}", obj_SalaryBulkDto);

            if (obj_SalaryBulkDto == null || !ModelState.IsValid)
                return BadRequest();
            Log.Information("Entering _Salary_BL.CreateBulkSalary ", obj_SalaryBulkDto);
            var result = await _Salary_BL.CreateBulkSalary(obj_SalaryBulkDto);


            if (!result.IsSuccessSalaryResponse)
            {

                return BadRequest(new SalaryResponse { Errors = result.Errors });
            }
            Log.Information("Successfully added attendance in Business Layer for: {@SalaryBulkDto}", obj_SalaryBulkDto);
            Log.Information("Exiting AddAttendence in Controller with created details: {@SalaryBulkDto}", obj_SalaryBulkDto);

            return StatusCode(200);

        }



        [HttpPut("SalaryBulkUpdate")]
        public async Task<ActionResult> SalaryBulkUpdate([FromBody] SalaryBulkUpdateDto salaryBulkUpdateDto)
        {

            foreach (var Salary in salaryBulkUpdateDto.SalaryUpdateDtos)
            {
                foreach (var Salarydetail in Salary.SalaryDetailDtos)
                {
                    foreach (var SalaryLoanRecover in Salary.SalaryLoanRecoveryDtos)
                    {

                        if (Salary.SalaryID == null && Salarydetail.SalaryDetailId == null && SalaryLoanRecover.SalaryLoanRecoveryId == null && Salary.EmployeeAttendanceDto.EmployeeAttendanceId == null || !ModelState.IsValid)
                        {
                            return BadRequest();
                        }

                    }
                }
            }
            await _Salary_BL.SalaryBulkUpdate(salaryBulkUpdateDto);
            return NoContent();
        }





        //SalaryFreezing....................x........................x.........................................x.........................x...........................x........................x

        [HttpPost("CreateSalaryFreezing")]
        public async Task<IActionResult> CreateSalaryFreezing([FromBody] SalaryFreezingDto obj_SalaryFreezingDto)
        {
            if (obj_SalaryFreezingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Salary_BL.CreateSalaryFreezing(obj_SalaryFreezingDto);


            if (!result.IsSuccessfulSalaryFreezing)
            {

                return BadRequest(new SalaryFreezingResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("SalaryFreezingList")]
        public List<SalaryFreezingFieldDto> SalaryFreezingList()
        {
            return _Salary_BL.SalaryFreezingList();
        }


        [HttpGet("SalaryFreezingById")]
        public async Task<ActionResult<SalaryFreezingFieldDto>> SalaryFreezingById(Guid guidSalaryFreezingId)
        {
            var salaryById = await _Salary_BL.SalaryFreezingById(guidSalaryFreezingId);
            if (salaryById == null)
            {
                return NotFound("invalid Id");
            }
            return (salaryById);
        }



        [HttpPut("SalaryFreezingUpdate")]
        public async Task<ActionResult> SalaryFreezingUpdate([FromBody] SalaryFreezingDto salaryFreezingDto)
        {
            if (salaryFreezingDto.SalaryFreezingID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Salary_BL.SalaryFreezingUpdate(salaryFreezingDto);
            return NoContent();
        }



        [HttpDelete("DeleteSalaryFreezing")]
        public async Task<bool> DeleteSalaryFreezing(Guid guidSalaryFreezingId)
        {
            var salaryToDelet = await _Salary_BL.DeleteSalaryFreezing(guidSalaryFreezingId);

            return salaryToDelet;

        }


        [HttpGet("GetPaymentAdviceReport")]
        public async Task<IActionResult> GetPaymentAdviceReport(string type, string month, string salaryYear)
        {
            var result = await _Salary_BL.GetPaymentAdviceReport(type, month, salaryYear);
            return Ok(result);
        }




        [HttpGet("GetEmployeeCtcAndAttendance")]
        public async Task<IActionResult> GetEmployeeCtcAndAttendance(Guid employeeId, string month, string year)
        {
            var result = await _Salary_BL.GetEmployeeCtcAndAttendance(employeeId, month, year);

            if (result == null)
                return NotFound("Employee data not found for the given month/year.");

            return Ok(result);
        }

        [HttpGet("GetActiveSalaryRecords")]
        public async Task<IActionResult> GetActiveSalaryRecords(Guid guidEmployeeId, string AttendanceMonth, string Year)
        {
            var result = await _Salary_BL.GetActiveSalaryRecords(guidEmployeeId, AttendanceMonth, Year);

            if (result == null || !result.Any())
                return NotFound("No active salary records found for the given filters.");

            return Ok(result);
        }

        [HttpPut("UpdateEmployeeCtcAndAttendance")]
        public async Task<IActionResult> UpdateEmployeeCtcAndAttendance([FromBody] EmployeeCtcAttendanceResponseDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid data");

            var result = await _Salary_BL.UpdateEmployeeCtcAndAttendance(dto);

            if (result)
                return Ok(new { Message = "Employee CTC and Attendance updated successfully." });
            else
                return StatusCode(500, "An error occurred while updating data.");
        }

        [HttpGet("GetDistinctMonths")]
        public async Task<IActionResult> GetDistinctMonths()
        {
            var months = await _Salary_BL.GetDistinctMonths();
            return Ok(months);
        }

        [HttpGet("GetEmployeesByMonth")]
        public async Task<IActionResult> GetEmployeesByMonth(string month)
        {
            if (string.IsNullOrEmpty(month))
                return BadRequest("Month parameter is required");

            var employees = await _Salary_BL.GetEmployeesByMonth(month);
            return Ok(employees);
        }

        [HttpGet("GetSalarySummary")]
        public async Task<IActionResult> GetSalarySummary(string month, string year)
        {
            if (string.IsNullOrEmpty(month))
                return BadRequest("Month parameter is required");

            if (string.IsNullOrEmpty(year))
                return BadRequest("Year parameter is required");

            var summary = await _Salary_BL.GetSalarySummary(month, year);
            
            if (summary == null)
                return NotFound("No salary data found for the specified month and year.");

            return Ok(summary);
        }

    }
}
