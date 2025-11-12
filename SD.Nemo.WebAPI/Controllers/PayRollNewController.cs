using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollNewController : ControllerBase
    {
        private readonly IPayRollNew_BL _PayRollNew_BL;
        private readonly ILogger<PayRollNewController> _logger;
        public PayRollNewController(IPayRollNew_BL PayRollNew_BL, ILogger<PayRollNewController> logger)
        {
            _PayRollNew_BL = PayRollNew_BL;
            _logger = logger;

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

                foreach (var PayheadSalb in data.payHeadSlabDtos)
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


        [AllowAnonymous]
        [HttpGet("PayHeadCommanById")]
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Client)]
        public async Task<List<PayHeadFieldResponseList>> PayHeadCommanById(Guid guidPayHeadId)
        {
            _logger.LogInformation(" PayHeadCommanById in controller request with Guid: {Guid}", guidPayHeadId);

            var result = await _PayRollNew_BL.PayHeadCommanById(guidPayHeadId);

            _logger.LogInformation("PayHeadCommanById response: {Response}", JsonConvert.SerializeObject(result));
            return result;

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


        //ESI....................................x....................................................x..................................................x.................................................x


        [HttpPost("CreateESICalculationMonthLimit")]
        public async Task<IActionResult> CreateESICalculationMonthLimit([FromBody] ESICalculationMonthLimitDto eSICalculationMonthLimitDto)
        {
            if (eSICalculationMonthLimitDto == null || !ModelState.IsValid)
                return BadRequest();

            var result = await _PayRollNew_BL.CreateESICalculationMonthLimit(eSICalculationMonthLimitDto);

            if (!result.IsSuccessfulProfessionalTax)
                return BadRequest(new ProfessionalTaxResponse { Errors = result.Errors });

            return StatusCode(200);
        }

        [HttpGet("ESICalculationMonthLimitList")]
        public List<ESICalculationMonthLimitDto> ESICalculationMonthLimitList()
        {
            return _PayRollNew_BL.ESICalculationMonthLimitList();
        }

        [HttpGet("ESICalculationMonthLimitListById")]
        public async Task<ActionResult<ESICalculationMonthLimitDto>> ESICalculationMonthLimitListById(Guid ESICalculationMonthLimitID)
        {
            var data = await _PayRollNew_BL.ESICalculationMonthLimitListById(ESICalculationMonthLimitID);
            if (data == null)
                return NotFound("Invalid Id");
            return data;
        }

        [HttpPut("ESICalculationMonthLimitUpdate")]
        public async Task<ActionResult> ESICalculationMonthLimitUpdate([FromBody] ESICalculationMonthLimitDto eSICalculationMonthLimitDto)
        {
            if (eSICalculationMonthLimitDto.ESICalculationMonthLimitID == Guid.Empty || !ModelState.IsValid)
                return BadRequest();

            await _PayRollNew_BL.ESICalculationMonthLimitUpdate(eSICalculationMonthLimitDto);
            return NoContent();
        }




    }
}
