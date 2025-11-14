using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanySettingsController : ControllerBase
    {

        private readonly ICompanySettingsBAL _companySettingsBAL;

        public CompanySettingsController(ICompanySettingsBAL companySettingsBAL)
        {
            _companySettingsBAL = companySettingsBAL;

        }


        [HttpGet("List")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _companySettingsBAL.GetAllSettingsAsync();
            return Ok(result);
        }



        [HttpGet("CompanySettingsId")]
        public async Task<IActionResult> GetById(Guid CompanySettingsId)
        {
            var result = await _companySettingsBAL.GetSettingsByIdAsync(CompanySettingsId);
            if (result == null)
                return NotFound("Settings not found.");

            return Ok(result);
        }


        [HttpGet("companyId")]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var result = await _companySettingsBAL.GetSettingsByCompanyIdAsync(companyId);
            return Ok(result);
        }




        [HttpPost("CreateCompanySettings")]
        public async Task<IActionResult> Create([FromBody] CompanySettingsDTO settingsDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _companySettingsBAL.CreateSettingsAsync(settingsDto);
            if (success)
                return Ok("Settings created successfully.");

            return StatusCode(500, "Error creating settings.");
        }



        [HttpPut("UpdateCompanySettings")]
        public async Task<IActionResult> Update([FromBody] CompanySettingsDTO settingsDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _companySettingsBAL.UpdateSettingsAsync(settingsDto);
            if (success)
                return Ok("Settings updated successfully.");

            return StatusCode(500, "Error updating settings.");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid CompanySettingsId)
        {
            var success = await _companySettingsBAL.DeleteSettingsAsync(CompanySettingsId);
            if (success)
                return Ok("Settings deleted successfully.");

            return StatusCode(500, "Error deleting settings.");
        }

    }

}
