using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GratuityRuleController : ControllerBase
    {

        private readonly IGratuityRule_BL _GratuityRule_BL;
        public GratuityRuleController(IGratuityRule_BL GratuityRule_BL)
        {
            _GratuityRule_BL = GratuityRule_BL;
        }

        [HttpPost("CreateGratuityRule")]
        public async Task<IActionResult> CreateGratuityRule([FromBody] GratuityRuleDto obj_GratuityRuleDto)
        {
            if (obj_GratuityRuleDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _GratuityRule_BL.CreateGratuityRule(obj_GratuityRuleDto);


            if (!result.IsSuccessfulGratuityRule)
            {

                return BadRequest(new GratuityRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("GratuityRuleList")]
        public List<GratuityRuleDto> GratuityRuleList()
        {
            return _GratuityRule_BL.GratuityRuleList();
        }

        [HttpGet("GratuityRuleById")]

        public async Task<ActionResult<GratuityRuleDto>> GratuityRuleById(Guid guidGratuityRuleId)
        {
            var gratuityRuleDto = await _GratuityRule_BL.GratuityRuleById(guidGratuityRuleId);
            if (gratuityRuleDto == null)
            {
                return NotFound("invalid Id");
            }
            return (gratuityRuleDto);
        }


        [HttpPut("GratuityRuleUpdate")]
        public async Task<ActionResult> GratuityRuleUpdate([FromBody] GratuityRuleDto gratuityRuleDto)
        {
            if (gratuityRuleDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _GratuityRule_BL.GratuityRuleUpdate(gratuityRuleDto);
            return NoContent();
        }


        [HttpDelete("DeleteGratuityRule")]
        public async Task<bool> DeleteGratuityRule(Guid guidGratuityRuleId)
        {
            var GratuityRuleToDelet = await _GratuityRule_BL.DeleteGratuityRule(guidGratuityRuleId);

            return GratuityRuleToDelet;

        }

    }
}
