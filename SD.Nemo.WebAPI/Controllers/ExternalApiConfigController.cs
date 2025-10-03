using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalApiConfigController : ControllerBase
    {
        private readonly IExternalApiConfigService_BL _configService;

        public ExternalApiConfigController(IExternalApiConfigService_BL configService)
        {
            _configService = configService;
        }

        [HttpPost("addExternalApiConfig")]
        public async Task<IActionResult> addExternalApiConfig([FromBody] ExternalApiConfigDto config)
        {
            await _configService.AddConfigAsync(config);
            return Ok("Config inserted successfully");
        }

        [HttpGet("getExternalApiConfig")]
        public async Task<IActionResult> getExternalApiConfig(int name)
        {
            var config = await _configService.GetConfigAsync(name);
            if (config == null)
                return NotFound("Config not found");

            return Ok(config);
        }

        [HttpPut("UpdateConfig")]
        public async Task<IActionResult> UpdateConfig([FromBody] ExternalApiConfigDto configDto)
        {
            await _configService.UpdateConfigAsync(configDto);
            return Ok("Config updated successfully");
        }

        [HttpDelete("DeleteConfig")]
        public async Task<IActionResult> DeleteConfig(Guid id)
        {
            await _configService.DeleteConfigAsync(id);
            return Ok("Config deleted successfully");
        }
    }
}

