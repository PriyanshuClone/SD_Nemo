using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {

        private readonly IDepartment_BL _Department_BL;
        public DepartmentController(IDepartment_BL Department_BL)
        {
            _Department_BL = Department_BL;
        }

        [HttpPost("CreateDepartment")]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto obj_DepartmentDto)
        {
            if (obj_DepartmentDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Department_BL.CreateDepartment(obj_DepartmentDto);


            if (!result.IsSuccessfulDepartment)
            {

                return BadRequest(new DepartmentResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("DepartmentList")]
        public List<DepartmentDto> DepartmentList()
        {
            return _Department_BL.DepartmentList();
        }

        [HttpGet("DepartmentById")]

        public async Task<ActionResult<DepartmentDto>> DepartmentById(Guid guidDepartmentById)
        {
            var DepartmentRequestDto = await _Department_BL.DepartmentById(guidDepartmentById);
            if (DepartmentRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (DepartmentRequestDto);
        }


        [HttpPut("DepartmentUpdate")]
        public async Task<ActionResult> DepartmentUpdate([FromBody] DepartmentDto departmentDto)
        {
            if (departmentDto.DepartmentId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Department_BL.DepartmentUpdate(departmentDto);
            return NoContent();
        }


        [HttpDelete("DeleteDepartment")]
        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            var DepartmentToDelet = await _Department_BL.DeleteDepartment(guidDepartmentById);

            return DepartmentToDelet;

        }


    }
}
