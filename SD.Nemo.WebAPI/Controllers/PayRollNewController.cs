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

        [HttpPost("CreatePayRollComman")]
        public async Task<IActionResult> CreatePayRollComman([FromBody] PayHeadCommanDto obj_PayHeadCommanDto)
        {
            if (obj_PayHeadCommanDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRollNew_BL.CreatePayRollComman(obj_PayHeadCommanDto);


            if (!result.IsSuccessfulPayHead)
            {

                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }



    }
}
