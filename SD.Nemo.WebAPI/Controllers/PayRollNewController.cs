using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD_Nemo_API.Data;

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

      
        [HttpPost("CreatePayHeadCommon")]
        public async Task<IActionResult> CreatePayHeadCommon([FromBody] PayHeadCommonDto obj_PayHeadCommonDto)
        {
            if (obj_PayHeadCommonDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRollNew_BL.CreatePayHeadCommon(obj_PayHeadCommonDto);


            if (!result.IsSuccessfulPayHead)
            {

                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }







        //payheadCommanUpdate......................x...........................................x....................................x.....................................x..x


      

        [HttpPut("PayHeadCommanUpdate")]
        public async Task<ActionResult> PayHeadCommanUpdate([FromBody] PayHeadCommonDto payHeadCommonDto)
        {
            foreach (var data in payHeadCommonDto.payHeadDetailDto)
            {
                var PayHeadDetailId = data.PayHeadDetailId;
                var payheadcalculation = data.payHeadCalculationDtos;

                foreach (var PayheadSalb in data.payHeadSlabDtos )
                {
                    var PayheadSalbId = PayheadSalb.PayHeadSlabId;
                    foreach (var PayHeadSlapMappinh in PayheadSalb.PayHeadSlabMappingDtos)
                    {

                        foreach (var PayheadCalculationId in payheadcalculation)
                        {
                            var Id = PayheadCalculationId.PayHeadCalculationId;

                            if (payHeadCommonDto.payHeadDto.PayHeadId == null && PayheadSalbId == null && Id == null && PayHeadDetailId == null && PayHeadSlapMappinh.PayHeadSlabMappingId == null || !ModelState.IsValid)
                            {
                                return BadRequest();
                            }
                        }
                    }
                }
            }
            await _PayRollNew_BL.PayHeadCommanUpdate(payHeadCommonDto);
            return NoContent();

        }





        [HttpGet("PayHeadCommanById")]

        public List<PayHeadFieldResponseList> PayHeadCommanById(Guid guidPayHeadId)

        {
            return _PayRollNew_BL.PayHeadCommanById(guidPayHeadId);
           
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
