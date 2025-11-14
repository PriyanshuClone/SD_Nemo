using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UtilityFinancialYearController : ControllerBase
    {
        private readonly IUtilityFinancialYear_BL _UtilityFinancialYear_BL;
        public UtilityFinancialYearController(IUtilityFinancialYear_BL UtilityFinancialYear_BL)
        {
            _UtilityFinancialYear_BL = UtilityFinancialYear_BL;
        }

        [HttpPost("CreateUtilityFinancialYear")]
        public async Task<IActionResult> CreateUtilityFinancialYear([FromBody] UtilityFinancialYearDto obj_UtilityFinancialYearDto)
        {
            if (obj_UtilityFinancialYearDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _UtilityFinancialYear_BL.CreateUtilityFinancialYear(obj_UtilityFinancialYearDto);


            if (!result.IsSuccessfulUtilityFinancialYear)
            {

                return BadRequest(new UtilityFinancialYearResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("UtilityFinancialYeartList")]
        public List<UtilityFinancialYearDto> UtilityFinancialYeartList()
        {
            return _UtilityFinancialYear_BL.UtilityFinancialYeartList();
        }

        [HttpGet("UtilityFinancialYearById")]

        public async Task<ActionResult<UtilityFinancialYearDto>> UtilityFinancialYearById(Guid guidutilityFinancialYear)
        {
            var utilityFinancialYearById = await _UtilityFinancialYear_BL.UtilityFinancialYearById(guidutilityFinancialYear);
            if (utilityFinancialYearById == null)
            {
                return NotFound("invalid Id");
            }
            return (utilityFinancialYearById);
        }


        [HttpPut("UtilityFinancialYearUpdate")]
        public async Task<ActionResult> UtilityFinancialYearUpdate([FromBody] UtilityFinancialYearDto utilityFinancialYearDto)
        {
            if (utilityFinancialYearDto.UtilityFinancialYearId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _UtilityFinancialYear_BL.UtilityFinancialYearUpdate(utilityFinancialYearDto);
            return NoContent();
        }


        [HttpDelete("DeleteUtilityFinancialYear")]
        public async Task<bool> DeleteUtilityFinancialYear(Guid guidutilityFinancialYear)
        {
            var DeleteUtilityFinancialYearToDelet = await _UtilityFinancialYear_BL.DeleteUtilityFinancialYear(guidutilityFinancialYear);

            return DeleteUtilityFinancialYearToDelet;

        }
    }
}
