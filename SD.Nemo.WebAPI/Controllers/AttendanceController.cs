using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SD.Nemo.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService_BL _attendanceService;

        public AttendanceController(IAttendanceService_BL attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost("CreateEmployeeAttendance")]
        [AllowAnonymous] // Usually mobile apps might need initial anonymous access or their own auth
        public async Task<IActionResult> CreateEmployeeAttendance([FromBody] FaceVerifyRequest request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _attendanceService.CreateEmployeeAttendance(request);
            
            if (result.Success)
            {
                return Ok(result);
            }
            
            return BadRequest(result);
        }

        [HttpPost("CreateEmployeesAttendance")]
        public async Task<IActionResult> CreateEmployeesAttendance([FromBody] List<FaceVerifyRequest> requests)
        {
            if (requests == null || requests.Count == 0)
            {
                return BadRequest("Request list cannot be empty.");
            }

            var results = await _attendanceService.CreateEmployeesAttendance(requests);
            return Ok(results);
        }

        [HttpPost("RegisterEmployeeFace")]
        public async Task<IActionResult> RegisterEmployeeFace([FromBody] FaceEnrollRequest request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _attendanceService.RegisterEmployeeFace(request);
            return Ok(result);
        }

        [HttpPut("UpdateEmployeeFace")]
        public async Task<IActionResult> UpdateEmployeeFace([FromBody] FaceEnrollRequest request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _attendanceService.UpdateEmployeeFace(request);
            return Ok(result);
        }
    }
}
