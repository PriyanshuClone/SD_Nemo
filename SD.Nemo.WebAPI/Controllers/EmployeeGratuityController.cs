using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeGratuityController : ControllerBase
    {

        private readonly IEmployeeGratuity_BL _EmployeeGratuity_BL;
        public EmployeeGratuityController(IEmployeeGratuity_BL EmployeeGratuity_BL)
        {
            _EmployeeGratuity_BL = EmployeeGratuity_BL;
        }

        [HttpPost("CreateEmployeeGratuity")]
        public async Task<IActionResult> CreateEmployeeGratuity([FromBody] EmployeeGratuityDto obj_EmployeeGratuityDto)
        {
            if (obj_EmployeeGratuityDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeGratuity_BL.CreateEmployeeGratuity(obj_EmployeeGratuityDto);


            if (!result.IsSuccessfulEmployeeGratuity)
            {

                return BadRequest(new EmployeeGratuityResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeGratuityList")]
        public List<EmployeeGratuityDto> EmployeeGratuityList()
        {
            return _EmployeeGratuity_BL.EmployeeGratuityList();
        }

        [HttpGet("EmployeeGratuityById")]

        public async Task<ActionResult<EmployeeGratuityDto>> EmployeeGratuityById(Guid guidEmployeeGratuityId)
        {
            var employeeGratuityDto = await _EmployeeGratuity_BL.EmployeeGratuityById(guidEmployeeGratuityId);
            if (employeeGratuityDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeGratuityDto);
        }


        [HttpPut("EmployeeGratuityUpdate")]
        public async Task<ActionResult> EmployeeGratuityUpdate([FromBody] EmployeeGratuityDto employeeGratuityDto)
        {
            if (employeeGratuityDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _EmployeeGratuity_BL.EmployeeGratuityUpdate(employeeGratuityDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeGratuity")]
        public async Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId)
        {
            var EmployeeGratuityToDelet = await _EmployeeGratuity_BL.DeleteEmployeeGratuity(guidEmployeeGratuityId);

            return EmployeeGratuityToDelet;

        }



    }
}
