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
    public class DepartmentController : ControllerBase
    {

        private readonly IDepartment_BL _Department_BL;
        private  readonly ILogger<DepartmentController> _logger;
        public DepartmentController(IDepartment_BL Department_BL , ILogger<DepartmentController> logger)
        {
            _Department_BL = Department_BL;
            _logger = logger;
        }

        [HttpPost("CreateDepartment")]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto obj_DepartmentDto)
        {
            _logger.LogInformation("CreateDepartment in  controller with Request{DepartmentDto}" , obj_DepartmentDto);
            if (obj_DepartmentDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Department_BL.CreateDepartment(obj_DepartmentDto);


            if (!result.IsSuccessfulDepartment)
            {
                _logger.LogError("failed to fetch data with {result.Errors}", result.Errors);
                return BadRequest(new DepartmentResponseDto { Errors = result.Errors });
            }

            _logger.LogInformation("CreateDepartment in  controller with response{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }

        [HttpGet("DepartmentList")]
        public List<DepartmentDto> DepartmentList()
        {
            _logger.LogInformation(" DepartmentList in controller start here ..");
            var result = _Department_BL.DepartmentList();
            _logger.LogInformation(" DepartmentList in controller end here with Response{result} ..", result);
            return result; 
        }


        [HttpGet("DepartmentById")]
        public async Task<ActionResult<DepartmentDto>> DepartmentById(Guid guidDepartmentById)
        {
            _logger.LogInformation("DepartmentById in controller with Request{guidDepartmentById}", guidDepartmentById);
            var DepartmentRequestDto = await _Department_BL.DepartmentById(guidDepartmentById);
            if (DepartmentRequestDto == null)
            {
                _logger.LogError("failed to fetch data{guidDepartmentById}", guidDepartmentById);
                return NotFound("invalid Id");
            }

            _logger.LogInformation("DepartmentById in controller with Request{DepartmentRequestDto}", DepartmentRequestDto);
            return (DepartmentRequestDto);
        }


        [HttpPut("DepartmentUpdate")]
        public async Task<ActionResult> DepartmentUpdate([FromBody] DepartmentDto departmentDto)
        {
            _logger.LogInformation("DepartmentUpdate in controller with Request{DepartmentDto}" , departmentDto);
            if (departmentDto.DepartmentId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Department_BL.DepartmentUpdate(departmentDto);

            _logger.LogInformation("  successfully update data in DepartmentUpdate  controller");
            return NoContent();
        }


        [HttpDelete("DeleteDepartment")]
        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            _logger.LogInformation("DeleteDepartment in controller with {guidDepartmentById}" , guidDepartmentById);
            var DepartmentToDelet = await _Department_BL.DeleteDepartment(guidDepartmentById);

            _logger.LogInformation("DeleteDepartment in controller with Response{DepartmentToDelet}", DepartmentToDelet);

            return DepartmentToDelet;

        }


    }
}
