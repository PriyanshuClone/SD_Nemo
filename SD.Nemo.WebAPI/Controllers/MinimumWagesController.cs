using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MinimumWagesController : ControllerBase
    {

        private readonly IMinimumWages_BL _MinimumWages_BL;
        public MinimumWagesController(IMinimumWages_BL MinimumWages_BL)
        {
            _MinimumWages_BL = MinimumWages_BL;
        }

        [HttpPost("CreateMinimumWagesCategory")]
        public async Task<IActionResult> CreateMinimumWagesCategory([FromBody] MinimumWagesCategoryDto obj_MinimumWagesCategoryDto)
        {
            if (obj_MinimumWagesCategoryDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _MinimumWages_BL.CreateMinimumWagesCategory(obj_MinimumWagesCategoryDto);


            if (!result.IsSuccessfulMinimumWagesCategory)
            {
                return StatusCode(500, new MinimumWagesCategoryResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("MinimumWagesCategoryList")]
        public List<MinimumWagesCategoryDto> MinimumWagesCategoryList()
        {
            return _MinimumWages_BL.MinimumWagesCategoryList();
        }

        [HttpGet("MinimumWagesCategoryById")]

        public async Task<ActionResult<MinimumWagesCategoryDto>> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById)
        {
            var minimumWagesCategoryDto = await _MinimumWages_BL.MinimumWagesCategoryById(guidMinimumWagesCategoryById);
            if (minimumWagesCategoryDto == null)
            {
                return NotFound("invalid Id");
            }
            return (minimumWagesCategoryDto);
        }


        [HttpPut("MinimumWagesCategoryUpdate")]
        public async Task<ActionResult> MinimumWagesCategoryUpdate([FromBody] MinimumWagesCategoryDto minimumWagesCategoryDto)
        {
            if (minimumWagesCategoryDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _MinimumWages_BL.MinimumWagesCategoryUpdate(minimumWagesCategoryDto);
            return NoContent();
        }


        [HttpDelete("DeleteMinimumWagesCategory")]
        public async Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById)
        {
            var minimumWagesCategoryToDelet = await _MinimumWages_BL.DeleteMinimumWagesCategory(guidMinimumWagesCategoryById);

            return minimumWagesCategoryToDelet;

        }




        ///MinimumWagesDto..........................x..................................x.....................x....................x.....................x.....................x....................x.....................x




        [HttpPost("CreateMinimumWages")]
        public async Task<IActionResult> CreateMinimumWages([FromBody] MinimumWagesDto obj_MinimumWagesDto)
        {
            if (obj_MinimumWagesDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _MinimumWages_BL.CreateMinimumWages(obj_MinimumWagesDto);


            if (!result.IsSuccessfulMinimumWages)
            {
                return StatusCode(500, new MinimumWagesResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("MinimumWagesList")]
        public List<MinimumWagesFieldDto> MinimumWagesList()
        {
            return _MinimumWages_BL.MinimumWagesList();
        }

        [HttpGet("MinimumWagesById")]

        public async Task<ActionResult<MinimumWagesFieldDto>> MinimumWagesById(Guid guidMinimumWagesById)
        {
            var minimumWagesDto = await _MinimumWages_BL.MinimumWagesById(guidMinimumWagesById);
            if (minimumWagesDto == null)
            {
                return NotFound("invalid Id");
            }
            return (minimumWagesDto);
        }


        [HttpPut("MinimumWagesUpdate")]
        public async Task<ActionResult> MinimumWagesUpdate([FromBody] MinimumWagesDto minimumWagesDto)
        {
            if (minimumWagesDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _MinimumWages_BL.MinimumWagesUpdate(minimumWagesDto);
            return NoContent();
        }


        [HttpDelete("DeleteMinimumWages")]
        public async Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById)
        {
            var minimumWagesToDelet = await _MinimumWages_BL.DeleteMinimumWages(guidMinimumWagesById);

            return minimumWagesToDelet;

        }







    }
}
