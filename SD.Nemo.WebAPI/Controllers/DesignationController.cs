using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {


        private readonly IDesignation_BL _Designation_BL;
        public DesignationController(IDesignation_BL designation_BL)
        {
            _Designation_BL = designation_BL;
        }

        [HttpPost("CreateDesignation")]
        public async Task<IActionResult> CreateDesignation([FromBody] DesignationDto obj_DesignationDto)
        {
            if (obj_DesignationDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Designation_BL.CreateDesignation(obj_DesignationDto);


            if (!result.IsSuccessfulDesignation)
            {

                return BadRequest(new DesignationResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("DesignationList")]
        public List<DesignationDto> DesignationList()
        {
            return _Designation_BL.DesignationList();
        }

        [HttpGet("DesignationById")]

        public async Task<ActionResult<DesignationDto>> DesignationById(Guid guidDesignationId)
        {
            var DesignationRequestDto = await _Designation_BL.DesignationById(guidDesignationId);
            if (DesignationRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (DesignationRequestDto);
        }


        [HttpPut("DesignationUpdate")]
        public async Task<ActionResult> DesignationUpdate([FromBody] DesignationDto designationDto)
        {
            if (designationDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Designation_BL.DesignationUpdate(designationDto);
            return NoContent();
        }


        [HttpDelete("DeleteDesignation")]
        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            var DesignationToDelet = await _Designation_BL.DeleteDesignation(guidDesignationId);

            return DesignationToDelet;

        }
    }
}
