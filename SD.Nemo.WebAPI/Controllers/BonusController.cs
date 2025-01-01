using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BonusController : ControllerBase
    {
        private readonly IBonus_BL _bonus_BL;
        public BonusController(IBonus_BL Bonus_BL)
        {
            _bonus_BL = Bonus_BL;
        }



        [HttpPost("CreateBonusParameter")]
        public async Task<IActionResult> CreateBonusParameter([FromBody] BonusParameterDto obj_BonusParameterDto)
        {
            if (obj_BonusParameterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusParameter(obj_BonusParameterDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusParameterList")]
        public List<BonusParameterDto> BonusParameterList()
        {
            return _bonus_BL.BonusParameterList();
        }

        [HttpGet("BonusParameterById")]

        public async Task<ActionResult<BonusParameterDto>> BonusParameterById(Guid guidBonusParameterId)
        {
            var bonus = await _bonus_BL.BonusParameterById(guidBonusParameterId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusParameterUpdate")]
        public async Task<ActionResult> BonusParameterUpdate([FromBody] BonusParameterDto bonusParameterDto)
        {
            if (bonusParameterDto.BonusParameterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusParameterUpdate(bonusParameterDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusParameter")]
        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusParameter(guidBonusParameterId);

            return bonusToDelet;

        }





        //Bonus Parameter......................x..........................x................................x...............................x


        [HttpPost("CreateBonusRuleRate")]
        public async Task<IActionResult> CreateBonusRuleRate([FromBody] BonusRuleRateDto obj_BonusRuleRateDto)
        {
            if (obj_BonusRuleRateDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusRuleRate(obj_BonusRuleRateDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusRuleRateList")]
        public List<BonusRuleRateDto> BonusRuleRateList()
        {
            return _bonus_BL.BonusRuleRateList();
        }

        [HttpGet("BonusRuleRateById")]

        public async Task<ActionResult<BonusRuleRateDto>> BonusRuleRateById(Guid guidBonusRuleRateId)
        {
            var bonus = await _bonus_BL.BonusRuleRateById(guidBonusRuleRateId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusRuleRateUpdate")]
        public async Task<ActionResult> BonusRuleRateUpdate([FromBody] BonusRuleRateDto bonusRuleRateDto)
        {
            if (bonusRuleRateDto.BonusRuleRateId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusRuleRateUpdate(bonusRuleRateDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusRuleRate")]
        public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusRuleRate(guidBonusRuleRateId);

            return bonusToDelet;

        }




    }
}
