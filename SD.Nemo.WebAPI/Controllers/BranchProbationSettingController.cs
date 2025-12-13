using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchProbationSettingController : ControllerBase
    {
        private readonly IBranchProbationSetting_BL _service;

        public BranchProbationSettingController(IBranchProbationSetting_BL service)
        {
            _service = service;
        }

        [HttpGet("GetAllBranchProbationSetting")]
        public async Task<IActionResult> GetAllBranchProbationSetting()
        {
            var list = await _service.GetAllBranchProbationSettingAsync();
            return Ok(list);
        }

        [HttpGet("GetBranchProbationSettingById/{id}")]
        public async Task<IActionResult> GetBranchProbationSettingById(Guid id)
        {
            var item = await _service.GetBranchProbationSettingByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost("AddBranchProbationSetting")]
        public async Task<IActionResult> AddBranchProbationSetting([FromBody] BranchProbationSettingDto dto)
        {
            var created = await _service.AddBranchProbationSettingAsync(dto);
            return CreatedAtAction(nameof(GetBranchProbationSettingById), new { id = created.BranchProbationSettingId }, created);
        }

        [HttpPut("UpdateBranchProbationSetting/{id}")]
        public async Task<IActionResult> UpdateBranchProbationSetting(Guid id, [FromBody] BranchProbationSettingDto dto)
        {
            if (id != dto.BranchProbationSettingId)
                return BadRequest("ID mismatch");

            var updated = await _service.UpdateBranchProbationSettingAsync(dto);
            return Ok(updated);
        }

        [HttpDelete("DeleteBranchProbationSetting/{id}")]
        public async Task<IActionResult> DeleteBranchProbationSetting(Guid id)
        {
            var success = await _service.DeleteBranchProbationSettingAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
