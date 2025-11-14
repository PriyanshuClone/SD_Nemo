using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BiometricAttendanceController : ControllerBase
    {
        private readonly IAttendanceSyncService _attendanceSyncService;

        public BiometricAttendanceController(IAttendanceSyncService attendanceSyncService)
        {
            _attendanceSyncService = attendanceSyncService;
        }

        [HttpPost("SyncMonthly")]
        public async Task<IActionResult> SyncMonthlyAttendance()
        {
            var result = await _attendanceSyncService.SyncMonthlyAttendanceAsync();
            if (result)
                return Ok("Monthly attendance synced successfully.");
            else
                return StatusCode(500, "Failed to sync attendance.");
        }


        [HttpGet("PreviewCosecData")]
        public async Task<IActionResult> PreviewCosecData()
        {
            var data = await _attendanceSyncService.FetchCosecMonthlyAttendanceAsync();
            return Ok(data);
        }

    }
}
