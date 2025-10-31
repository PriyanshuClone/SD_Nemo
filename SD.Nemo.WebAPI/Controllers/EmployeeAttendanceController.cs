using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeAttendanceController : ControllerBase
    {

        private readonly IEmployeeAttendance_BL _EmployeeAttendance_BL;
        public EmployeeAttendanceController(IEmployeeAttendance_BL EmployeeAttendance_BL)
        {
            _EmployeeAttendance_BL = EmployeeAttendance_BL;
        }

        [HttpPost("CreateEmployeeAttendence")]
        public async Task<IActionResult> CreateEmployeeAttendance([FromBody] EmployeeAttendanceListDto employeeAttendanceListDto)
        {
            if (employeeAttendanceListDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeAttendance_BL.CreateEmployeeAttendance(employeeAttendanceListDto);


            if (!result.IsSuccessfulEmployeeAttendenceDetail)
            {

                return BadRequest(new EmployeeAttendanceResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }





        [HttpGet("EmployeeAttendanceListByMonth")]
        public List<EmployeeAttendanceFieldDto> EmployeeAttendanceListByMonth(string Month)
        {
            return _EmployeeAttendance_BL.EmployeeAttendanceListByMonth(Month);
        }

        [HttpGet("EmployeeAttendanceById")]

        public async Task<ActionResult<EmployeeAttendanceFieldDto>> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
        {
            var employeeAttendance = await _EmployeeAttendance_BL.EmployeeAttendanceById(guidEmployeeAttendanceId);
            if (employeeAttendance == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeAttendance);
        }





        [HttpPut("EmployeeAttendanceUpdate")]
        public async Task<ActionResult> EmployeeAttendanceUpdate([FromBody] EmployeeAttendanceListDto employeeAttendanceListDto)
        {

            foreach (var data in employeeAttendanceListDto.employeeAttendanceDtos)
            {
                var Id = data.EmployeeAttendanceId;


                if (Id == null || !ModelState.IsValid)
                {
                    return BadRequest();
                }
            }
            await _EmployeeAttendance_BL.EmployeeAttendanceUpdate(employeeAttendanceListDto);
            return NoContent();

        }





        [HttpDelete("DeleteEmployeeAttendance")]
        public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
        {
            var EmployeeAttendanceToDelet = await _EmployeeAttendance_BL.DeleteEmployeeAttendance(guidEmployeeAttendanceId);

            return EmployeeAttendanceToDelet;

        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GetMonthlyEmployeeAttendance")]
        public async Task<IActionResult> GetMonthlyEmployeeAttendance()
        {
            var attendanceData = await _EmployeeAttendance_BL.GetMonthlyEmployeeAttendanceAsync();
            return Ok(attendanceData);
        }


        [AllowAnonymous]
        [HttpGet("GetLeaveTypeList")]
        public async Task<IActionResult> GetLeaveTypeList()
        {
            var types = await _EmployeeAttendance_BL.GetLeaveTypesAsync();
            return Ok(types);
        }


        [AllowAnonymous]
        [HttpPost("InsertPayHeadValues")]
        public async Task<IActionResult> InsertPayHeadValues([FromBody] CtcInsertRequestDto request)
        {
            var result = await _EmployeeAttendance_BL.InsertCtcDetailsAsync(request);

            if (result.Contains("not found"))
                return BadRequest(result);

            return Ok(result);
        }



        [AllowAnonymous]
        [HttpPost("CreateEmployeesAttendance")]
        public async Task<IActionResult> CreateEmployeesAttendance([FromBody] List<EmployeeCtcAndAttendanceDto> employeeCtcAndAttendanceList)
        {
            if (employeeCtcAndAttendanceList == null || !employeeCtcAndAttendanceList.Any())
            {
                return BadRequest("Employee attendance list cannot be empty.");
            }

            var result = await _EmployeeAttendance_BL.CreateEmployeesAttendance(employeeCtcAndAttendanceList);

            if (result.IsSuccessfulEmployeeAttendenceDetail)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Employee attendance and CTC data created successfully.",
                    Errors = result.Errors
                });
            }
            else
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Some or all employee data could not be processed.",
                    Errors = result.Errors
                });
            }

        }


        [AllowAnonymous]
        [HttpGet("GetCtcDetails")]
        public async Task<IActionResult> GetCtcDetails(Guid employeeId)
        {
            var result = await _EmployeeAttendance_BL.GetCtcDetailsAsync(employeeId);

            if (result == null || !result.Any())
                return NotFound("No CTC details found for the given EmployeeId.");

            return Ok(result);
        }




        [AllowAnonymous]
        [HttpGet("GetMonthlyAttendanceWithCtc")]
        public async Task<IActionResult> GetMonthlyAttendanceWithCtc()
        {
            try
            {
                var result = await _EmployeeAttendance_BL.GetMonthlyEmployeeAttendancesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpPost("InsertDynamicLeaves")]
        public async Task<IActionResult> InsertDynamicLeaves([FromBody] EmployeeAttendanceListDto obj_EmployeeAttendanceListDto)
        {
            if (obj_EmployeeAttendanceListDto == null || obj_EmployeeAttendanceListDto.employeeAttendanceDtos == null)
                return BadRequest("Invalid data.");

            var result = await _EmployeeAttendance_BL.CreateDynamicLeaveApply(obj_EmployeeAttendanceListDto);

            if (result.IsSuccessfulLeaveApply)
                return Ok(result);
            else
                return StatusCode(500, result.Errors);
        }


        [AllowAnonymous]
        [HttpPost("ArchiveEmployeeAttendences")]
        public async Task<IActionResult> ArchiveEmployeeAttendences()
        {
            try
            {
                 await _EmployeeAttendance_BL.ArchiveOldAttendancesAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


      


        [AllowAnonymous]
        [HttpGet("GetAllHist_EmployeeMovement")]
        public async Task<IActionResult> GetAllHist_EmployeeMovement()
        {
            try
            {
                 var data = await _EmployeeAttendance_BL.GetAllHist_EmployeeMovement();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAllHist_EmployeeAttendence")]
        public async Task<IActionResult> GetAllHist_EmployeeAttendence()
        {
            try
            {
                var data  =  await _EmployeeAttendance_BL.GetAllHist_EmployeeAttendence();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAllEmployeeMovementHistory")]
        public async Task<IActionResult> GetAllEmployeeMovementHistory()
        {
            try
            {
                var data = await _EmployeeAttendance_BL.GetAllEmployeeMovementHistory();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAllEmployeeHistoryAttendance")]
        public async Task<IActionResult> GetAllEmployeeHistoryAttendance()
        {
            try
            {
                var data = await _EmployeeAttendance_BL.GetAllEmployeeHistoryAttendance();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }





    }
}

