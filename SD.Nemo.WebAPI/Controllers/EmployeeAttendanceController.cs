using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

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


                if ( Id == null || !ModelState.IsValid)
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


        [HttpGet]
        [Route("GetMonthlyEmployeeAttendance")]
        public async Task<IActionResult> GetMonthlyEmployeeAttendance()
        {
            var attendanceData = await _EmployeeAttendance_BL.GetMonthlyEmployeeAttendanceAsync();
            return Ok(attendanceData);
        }

    }
}

