using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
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
            public async Task<IActionResult> CreateEmployeeAttendance([FromBody] EmployeeAttendanceDto employeeAttendanceDto)
            {
                if (employeeAttendanceDto == null || !ModelState.IsValid)
                    return BadRequest();
                var result = await _EmployeeAttendance_BL.CreateEmployeeAttendance(employeeAttendanceDto);


                if (!result.IsSuccessfulEmployeeAttendenceDetail)
                {

                    return BadRequest(new EmployeeAttendanceResponseDto { Errors = result.Errors });
                }

                return StatusCode(200);

            }

            [HttpGet("EmployeeAttendanceList")]
            public List<EmployeeAttendanceDto> EmployeeAttendanceList()
            {
                return _EmployeeAttendance_BL.EmployeeAttendanceList();
            }

            [HttpGet("EmployeeAttendanceById")]

            public async Task<ActionResult<EmployeeAttendanceDto>> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
            {
                var employeeAttendance = await _EmployeeAttendance_BL.EmployeeAttendanceById(guidEmployeeAttendanceId);
                if (employeeAttendance == null)
                {
                    return NotFound("invalid Id");
                }
                return (employeeAttendance);
            }


            [HttpPut("EmployeeAttendanceUpdate")]
            public async Task<ActionResult> EmployeeAttendanceUpdate([FromBody] EmployeeAttendanceDto employeeAttendanceDto)
            {
                if (employeeAttendanceDto.Id == null || !ModelState.IsValid)
                {
                    return BadRequest();
                }
                await _EmployeeAttendance_BL.EmployeeAttendanceUpdate(employeeAttendanceDto);
                return NoContent();
            }


            [HttpDelete("DeleteEmployeeAttendance")]
            public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
            {
                var EmployeeAttendanceToDelet = await _EmployeeAttendance_BL.DeleteEmployeeAttendance(guidEmployeeAttendanceId);

                return EmployeeAttendanceToDelet;

            }



        
    }
}

