using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EsiRuleController : ControllerBase
    {
        private readonly IEsirule_BL _Esirule_BL;
        public EsiRuleController(IEsirule_BL Esirule_BL)
        {
            _Esirule_BL = Esirule_BL;
        }


        [HttpPost("CreateEsirule")]
        public async Task<IActionResult> CreateEsirule([FromBody] EsiruleDto obj_EsiruleDto)
        {
            if (obj_EsiruleDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Esirule_BL.CreateEsirule(obj_EsiruleDto);


            if (!result.IsSuccessfulEsirule)
            {

                return BadRequest(new EsiruleResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EsiruleList")]
        public List<EsiruleFildeResponseDto> EsiruleList()
        {
            return _Esirule_BL.EsiruleList();
        }


        [HttpGet("EsiruleById")]

        public async Task<ActionResult<EsiruleFildeResponseDto>> EsiruleById(Guid GuidEsiruleById)
        {
            var esiruleDto = await _Esirule_BL.EsiruleById(GuidEsiruleById);
            if (esiruleDto == null)
            {
                return NotFound("invalid Id");
            }
            return (esiruleDto);
        }


        [HttpPut("EsiruleByUpdate")]
        public async Task<ActionResult> EsiruleByUpdate([FromBody] EsiruleDto esiruleDto)
        {
            if (esiruleDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Esirule_BL.EsiruleByUpdate(esiruleDto);
            return NoContent();
        }


        [HttpDelete("DeleteEsirule")]
        public async Task<bool> DeleteEsirule(Guid GuidEsiruleById)
        {
            var EsiruleToDelet = await _Esirule_BL.DeleteEsirule(GuidEsiruleById);

            return EsiruleToDelet;

        }

    }
}
