using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResponsblityController : ControllerBase
    {
        private readonly IResponsblity_BL _Responsblity_BL;
        public ResponsblityController(IResponsblity_BL Responsblity_BL)
        {
            _Responsblity_BL = Responsblity_BL;
        }

        [HttpPost("CreateResponsblity")]
        public async Task<IActionResult> CreateResponsblity([FromBody] ResponsiblityMasterDto obj_ResponsiblityMasterDto)
        {
            if (obj_ResponsiblityMasterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Responsblity_BL.CreateResponsblity(obj_ResponsiblityMasterDto);


            if (!result.IsSuccessfulResponsiblity)
            {

                return BadRequest(new ResponsiblityResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ResponsblityList")]
        public List<ResponsiblityMasterDto> ResponsblityList()
        {
            return _Responsblity_BL.ResponsblityList();
        }

        [HttpGet("ResponsblityById")]

        public async Task<ActionResult<ResponsiblityMasterDto>> ResponsblityById(Guid ResponsiblityMasterID)
        {
            var Responsblity = await _Responsblity_BL.ResponsblityById(ResponsiblityMasterID);
            if (Responsblity == null)
            {
                return NotFound("invalid Id");
            }
            return (Responsblity);
        }


        [HttpPut("ResponsblityUpdate")]
        public async Task<ActionResult> ResponsblityUpdate([FromBody] ResponsiblityMasterDto obj_ResponsiblityMasterDto)
        {
            if (obj_ResponsiblityMasterDto.ResponsiblityMasterID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Responsblity_BL.ResponsblityUpdate(obj_ResponsiblityMasterDto);
            return NoContent();
        }


        [HttpDelete("DeleteResponsblity")]
        public async Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID)
        {
            var bonusToDelet = await _Responsblity_BL.DeleteResponsblity(ResponsiblityMasterID);

            return bonusToDelet;

        }

        //ResponsiblityArchMapping.......................................x.................................x..............................x....................................................x

        [HttpPost("CreateResponsiblityArchMapping")]
        public async Task<IActionResult> CreateResponsiblityArchMapping([FromBody] ResponsiblityArchMappingDto obj_ResponsiblityArchMappingDto)
        {
            if (obj_ResponsiblityArchMappingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Responsblity_BL.CreateResponsiblityArchMapping(obj_ResponsiblityArchMappingDto);


            if (!result.IsSuccessfulResponsiblity)
            {

                return BadRequest(new ResponsiblityResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ResponsiblityArchMappingList")]
        public List<ResponsiblityArchMappingDto> ResponsiblityArchMappingList()
        {
            return _Responsblity_BL.ResponsiblityArchMappingList();
        }

        [HttpGet("ResponsiblityArchMappingById")]
        public async Task<ActionResult<ResponsiblityArchMappingDto>> ResponsiblityArchMappingById(Guid ResponsibilityArchMappingID)
        {
            var ResponsiblityArchMapping = await _Responsblity_BL.ResponsiblityArchMappingById(ResponsibilityArchMappingID);
            if (ResponsiblityArchMapping == null)
            {
                return NotFound("invalid Id");
            }
            return (ResponsiblityArchMapping);
        }


        [HttpPut("ResponsiblityArchMappingUpdate")]
        public async Task<ActionResult> ResponsiblityArchMappingUpdate([FromBody] ResponsiblityArchMappingDto obj_ResponsiblityMasterDto)
        {
            if (obj_ResponsiblityMasterDto.ResponsibilityArchMappingID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Responsblity_BL.ResponsiblityArchMappingUpdate(obj_ResponsiblityMasterDto);
            return NoContent();
        }


        [HttpDelete("DeleteResponsiblityArchMapping")]
        public async Task<bool> DeleteResponsiblityArchMapping(Guid ResponsibilityArchMappingID)
        {
            var bonusToDelet = await _Responsblity_BL.DeleteResponsiblityArchMapping(ResponsibilityArchMappingID);

            return bonusToDelet;

        }


        //EmployeeResponsiblityMapping.......................................x.................................x..............................x....................................................x

        [HttpPost("CreateEmployeeResponsblityMapping")]
        public async Task<IActionResult> CreateEmployeeResponsblityMapping([FromBody] EmployeeResponsblityMappingDto obj_ResponsiblityArchMappingDto)
        {
            if (obj_ResponsiblityArchMappingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Responsblity_BL.CreateEmployeeResponsblityMapping(obj_ResponsiblityArchMappingDto);


            if (!result.IsSuccessfulResponsiblity)
            {

                return BadRequest(new ResponsiblityResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeResponsblityMappingList")]
        public List<EmployeeResponsblityMappingDto> EmployeeResponsblityMappingList()
        {
            return _Responsblity_BL.EmployeeResponsblityMappingList();
        }

        [HttpGet("EmployeeResponsblityMappingById")]
        public async Task<ActionResult<EmployeeResponsblityMappingDto>> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID)
        {
            var ResponsiblityArchMapping = await _Responsblity_BL.EmployeeResponsblityMappingById(EmployeeResponsblityMappingID);
            if (ResponsiblityArchMapping == null)
            {
                return NotFound("invalid Id");
            }
            return (ResponsiblityArchMapping);
        }


        [HttpPut("EmployeeResponsblityMappingUpdate")]
        public async Task<ActionResult> EmployeeResponsblityMappingUpdate([FromBody] EmployeeResponsblityMappingDto obj_ResponsiblityMasterDto)
        {
            if (obj_ResponsiblityMasterDto.EmployeeResponsblityMappingID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Responsblity_BL.EmployeeResponsblityMappingUpdate(obj_ResponsiblityMasterDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeResponsblityMapping")]
        public async Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID)
        {
            var bonusToDelet = await _Responsblity_BL.DeleteEmployeeResponsblityMapping(EmployeeResponsblityMappingID);

            return bonusToDelet;

        }


    }
}
