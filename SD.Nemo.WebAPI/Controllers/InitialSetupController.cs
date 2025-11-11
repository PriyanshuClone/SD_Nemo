using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InitialSetupController : ControllerBase
    {
        private readonly IInitialSetupService_BL _service;

        public InitialSetupController(IInitialSetupService_BL service) { _service = service; }

        [HttpGet("Initialstatus")]
        public async Task<ActionResult<InitialSetupStatusDto>> GetStatus(Guid CompanyBranchId)
        {
            var result = await _service.GetStatus(CompanyBranchId);
            if (result == null)
                return NotFound(); // 404 if status is missing
            return Ok(result);
        }

        [HttpGet("Initialsteps")]
        public async Task<ActionResult<List<InitialSetupStepDto>>> GetSteps(Guid CompanyBranchId)
            => Ok(await _service.GetSteps(CompanyBranchId));

        [HttpPost("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] InitialSetupStatusDto statusDto)
        {
            await _service.UpdateStatus(statusDto);
            return Ok();
        }

        [HttpPost("step")]
        public async Task<IActionResult> UpdateStep([FromBody] InitialSetupStepDto stepDto)
        {
            await _service.UpdateStep(stepDto);
            return Ok();
        }
    }

}
