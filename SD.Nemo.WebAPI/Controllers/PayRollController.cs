using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollController : ControllerBase
    {

        private readonly IPayRoll_BL _PayRoll_BL;
        public PayRollController(IPayRoll_BL PayRoll_BL)
        {
            _PayRoll_BL = PayRoll_BL;
        }

        [HttpPost("CreatePayHead")]
        public async Task<IActionResult> CreatePayHead([FromBody] PayHeadDto obj_PayHeadDto)
        {
            if (obj_PayHeadDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHead(obj_PayHeadDto);


            if (!result.IsSuccessfulPayHead)
            {

                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadList")]
        public List<PayHeadDto> PayHeadList()
        {
            return _PayRoll_BL.PayHeadList();
        }

        [HttpGet("PayHeadById")]

        public async Task<ActionResult<PayHeadDto>> PayHeadById(Guid guidPayHeadId)
        {
            var payheadDto = await _PayRoll_BL.PayHeadById(guidPayHeadId);
            if (payheadDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payheadDto);
        }


        [HttpPut("PayHeadUpdate")]
        public async Task<ActionResult> PayHeadUpdate([FromBody] PayHeadDto payHeadDto)
        {
            if (payHeadDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadUpdate(payHeadDto);
            return NoContent();
        }


        [HttpDelete("DeletePayHead")]
        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            var PayHeadToDelet = await _PayRoll_BL.DeletePayHead(guidPayHeadId);

            return PayHeadToDelet;

        }


    }
}
