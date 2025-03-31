using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {


        private readonly IDesignation_BL _Designation_BL;
        private readonly ILogger<DesignationController> _logger;
        public DesignationController(IDesignation_BL designation_BL, ILogger<DesignationController> logger)
        {
            _Designation_BL = designation_BL;
            _logger = logger;
        }

        [HttpPost("CreateDesignation")]
        public async Task<IActionResult> CreateDesignation([FromBody] DesignationDto obj_DesignationDto)
        {

            _logger.LogInformation("CreateDesignation in controller with Request{DesignationDto}" , obj_DesignationDto);
            if (obj_DesignationDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Designation_BL.CreateDesignation(obj_DesignationDto);


            if (!result.IsSuccessfulDesignation)
            {
                _logger.LogError("failed to create data {result.Errors}", result.Errors);
                return BadRequest(new DesignationResponseDto { Errors = result.Errors });
            }

            _logger.LogError("CreateDesignation in controller with Response{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }

        [HttpGet("DesignationList")]
        public List<DesignationDto> DesignationList()
        {
            _logger.LogInformation(" DesignationList in controller start here..");
            var result = _Designation_BL.DesignationList();
            _logger.LogInformation(" DesignationList in controller end here..");

            return result;
        }

        [HttpGet("DesignationById")]

        public async Task<ActionResult<DesignationDto>> DesignationById(Guid guidDesignationId)
        {
            _logger.LogInformation("DesignationById in controller with Request{guidDesignationId}", guidDesignationId);
            var DesignationRequestDto = await _Designation_BL.DesignationById(guidDesignationId);
            if (DesignationRequestDto == null)
            {
                _logger.LogError("failed to fetch{ guidDesignationId}", guidDesignationId);
                return NotFound("invalid Id");
            }

            _logger.LogInformation("DesignationById in controller with Response{DesignationRequestDto}", DesignationRequestDto);
            return (DesignationRequestDto);
        }


        [HttpPut("DesignationUpdate")]
        public async Task<ActionResult> DesignationUpdate([FromBody] DesignationDto designationDto)
        {
            _logger.LogInformation("DesignationUpdate in controller with Request{DesignationDto}", designationDto);
            if (designationDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Designation_BL.DesignationUpdate(designationDto);
            _logger.LogInformation("succesfully DesignationUpdate controller");

            return NoContent();
        }


        [HttpDelete("DeleteDesignation")]
        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            _logger.LogInformation("DeleteDesignation in controller {guidDesignationId}", guidDesignationId);
            var DesignationToDelet = await _Designation_BL.DeleteDesignation(guidDesignationId);

            _logger.LogInformation("DeleteDesignation in controller {guidDesignationId}", guidDesignationId);

            return DesignationToDelet;

        }
    }
}
