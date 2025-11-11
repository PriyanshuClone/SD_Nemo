using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomFormulaController : ControllerBase
    {

        private readonly ICustomFormula_BL _CustomFormula_BL;
        public CustomFormulaController(ICustomFormula_BL CustomFormula_BL)
        {
            _CustomFormula_BL = CustomFormula_BL;
        }


        [HttpPost("CreateCustomFormula")]
        public async Task<IActionResult> CreateCustomFormula([FromBody] CustomFormulaDto obj_CustomFormulaDto)
        {
            if (obj_CustomFormulaDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _CustomFormula_BL.CreateCustomFormula(obj_CustomFormulaDto);


            if (!result.IsSuccessfulCustomFormula)
            {
                return StatusCode(500, new CustomFormulaResponse { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("CustomFormulaList")]
        public List<CustomFormulaDto> CustomFormulaList()
        {
            return _CustomFormula_BL.CustomFormulaList();
        }

        [HttpGet("CustomFormulaById")]

        public async Task<ActionResult<CustomFormulaDto>> CustomFormulaById(Guid guidCustomFormulaId)
        {
            var customFormulaDto = await _CustomFormula_BL.CustomFormulaById(guidCustomFormulaId);
            if (customFormulaDto == null)
            {
                return NotFound("invalid Id");
            }
            return (customFormulaDto);
        }


        [HttpPut("CustomFormulaUpdate")]
        public async Task<ActionResult> CustomFormulaUpdate([FromBody] CustomFormulaDto customFormulaDto)
        {
            if (customFormulaDto.CustomFormulaId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _CustomFormula_BL.CustomFormulaUpdate(customFormulaDto);
            return NoContent();
        }


        [HttpDelete("DeletecustomFormula")]
        public async Task<bool> DeletecustomFormula(Guid guidCustomFormulaId)
        {
            var customFormulaToDelet = await _CustomFormula_BL.DeletecustomFormula(guidCustomFormulaId);

            return customFormulaToDelet;

        }


    }
}
