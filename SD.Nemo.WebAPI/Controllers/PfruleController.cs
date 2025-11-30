using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PfruleController : ControllerBase
    {

        private readonly IPfrule_BL _Pfrule_BL;
        public PfruleController(IPfrule_BL Pfrule_BL)
        {
            _Pfrule_BL = Pfrule_BL;
        }


        [HttpPost("CreatePfrule")]
        public async Task<IActionResult> CreatePfrule([FromBody] PfruleDto obj_PfruleDto)
        {
            if (obj_PfruleDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Pfrule_BL.CreatePfrule(obj_PfruleDto);


            if (!result.IsSuccessfulPfruleResponse)
            {

                return BadRequest(new PfruleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PfruleList")]
        public List<PfruleFieldResponseDto> PfruleList()
        {
            return _Pfrule_BL.PfruleList();
        }


        [HttpGet("PfruleById")]

        public async Task<ActionResult<PfruleFieldResponseDto>> PfruleById(Guid GuidPfrule)
        {
            var pfruleFieldResponseDto = await _Pfrule_BL.PfruleById(GuidPfrule);
            if (pfruleFieldResponseDto == null)
            {
                return NotFound("invalid Id");
            }
            return (pfruleFieldResponseDto);
        }


        [HttpPut("PfruleByUpdate")]
        public async Task<ActionResult> PfruleByUpdate([FromBody] PfruleDto pfruleDto)
        {
            if (pfruleDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Pfrule_BL.PfruleByUpdate(pfruleDto);
            return NoContent();
        }


        [HttpDelete("DeletePfrule")]
        public async Task<bool> DeletePfrule(Guid GuidPfrule)
        {
            var PfruleToDelet = await _Pfrule_BL.DeletePfrule(GuidPfrule);

            return PfruleToDelet;

        }

    }
}
