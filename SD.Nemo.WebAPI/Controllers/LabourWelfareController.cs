using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LabourWelfareController : ControllerBase
    {

        private readonly ILabourWelfare_BL _LabourWelfare_BL;
        public LabourWelfareController(ILabourWelfare_BL LabourWelfare_BL)
        {
            _LabourWelfare_BL = LabourWelfare_BL;
        }

        [HttpPost("CreateLabourWelfare")]
        public async Task<IActionResult> CreateLabourWelfare([FromBody] LabourWelfareDto obj_LabourWelfareDto)
        {
            if (obj_LabourWelfareDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _LabourWelfare_BL.CreateLabourWelfare(obj_LabourWelfareDto);


            if (!result.IsSuccessfulLabourWelfare)
            {

                return BadRequest(new LabourWelfareResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("LabourWelfareList")]
        public List<LabourWelfarefieldResponseDto> LabourWelfareList()
        {
            return _LabourWelfare_BL.LabourWelfareList();
        }

        [HttpGet("LabourWelfareById")]

        public async Task<ActionResult<LabourWelfareDto>> LabourWelfareById(Guid guidLabourWelfareId)
        {
            var labourWelfareDto = await _LabourWelfare_BL.LabourWelfareById(guidLabourWelfareId);
            if (labourWelfareDto == null)
            {
                return NotFound("invalid Id");
            }
            return (labourWelfareDto);
        }


        [HttpPut("LabourWelfareUpdate")]
        public async Task<ActionResult> LabourWelfareUpdate([FromBody] LabourWelfareDto labourWelfareDto)
        {
            if (labourWelfareDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _LabourWelfare_BL.LabourWelfareUpdate(labourWelfareDto);
            return NoContent();
        }


        [HttpDelete("DeleteLabourWelfare")]
        public async Task<bool> DeleteLabourWelfare(Guid guidLabourWelfareId)
        {
            var labourWelfareToDelet = await _LabourWelfare_BL.DeleteLabourWelfare(guidLabourWelfareId);

            return labourWelfareToDelet;

        }

    }
}
