using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BonusRuleController : ControllerBase
    {

        private readonly IBonusRule_BL _BonusRule_BL;
        public BonusRuleController(IBonusRule_BL BonusRule_BL)
        {
            _BonusRule_BL = BonusRule_BL;
        }

        [HttpPost("CreateBonusRule")]
        public async Task<IActionResult> CreateBonusRule([FromBody] BonusRuleDto obj_BonusRuleDto)
        {
            if (obj_BonusRuleDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _BonusRule_BL.CreateBonusRule(obj_BonusRuleDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusRuleList")]
        public List<BonusRuleResponseDto> BonusRuleList()
        {
            return _BonusRule_BL.BonusRuleList();
        }

        [HttpGet("BonusRuleById")]

        public async Task<ActionResult<BonusRuleResponseDto>> BonusRuleById(Guid guidBonusRuleId)
        {
            var bonusRule = await _BonusRule_BL.BonusRuleById(guidBonusRuleId);
            if (bonusRule == null)
            {
                return NotFound("invalid Id");
            }
            return (bonusRule);
        }

        [HttpGet("BonusRuleCommanById")]

        public List<BonusRuleResponseDto> BonusRuleCommanById(Guid guidBonusRuleId)
        {
            return _BonusRule_BL.BonusRuleCommanById(guidBonusRuleId);

        }



        [HttpPut("BonusRuleUpdate")]
        public async Task<ActionResult> BonusRuleUpdate([FromBody] BonusRuleDto bonusRuleDto)
        {
            if (bonusRuleDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _BonusRule_BL.BonusRuleUpdate(bonusRuleDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusRule")]
        public async Task<bool> DeleteBonusRule(Guid guidBonusRuleId)
        {
            var bonusRuleToDelet = await _BonusRule_BL.DeleteBonusRule(guidBonusRuleId);

            return bonusRuleToDelet;

        }
    }
}
