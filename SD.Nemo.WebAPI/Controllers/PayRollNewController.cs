using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollNewController : ControllerBase
    { 
        private readonly IPayRollNew_BL _PayRollNew_BL;
         public PayRollNewController(IPayRollNew_BL PayRollNew_BL)
        {
            _PayRollNew_BL = PayRollNew_BL;
        }

        ///payheadcomman.........................x......................................x.....................................x........................................x....................x

        [HttpPost("CreatePayHeadAndDetailCommon")]
        public async Task<IActionResult> CreatePayHeadAndDetailCommon([FromBody] PayHeadCommonDto obj_PayHeadCommanDto)
        {
            if (obj_PayHeadCommanDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRollNew_BL.CreatePayHeadAndDetailCommon(obj_PayHeadCommanDto);


            if (!result.IsSuccessfulPayHead)
            {

                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        ///payheadgroupcomman..................x...................................x..........................................x.....................................x



        [HttpPost("CreatePayheadGroupComman")]
        public async Task<IActionResult> CreatePayheadGroupComman([FromBody] PayHeadGroupCommanDto obj_PayHeadGroupCommanDto)
        {
            if (obj_PayHeadGroupCommanDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRollNew_BL.CreatePayheadGroupComman(obj_PayHeadGroupCommanDto);


            if (!result.IsSuccessfulPayHeadGroup)
            {

                return BadRequest(new PayHeadGroupResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }



    }
}
