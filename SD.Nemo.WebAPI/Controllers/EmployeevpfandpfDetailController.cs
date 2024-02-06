using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeevpfandpfDetailController : ControllerBase
    {


        private readonly IEmployeevpfandpfDetail_BL _EmployeevpfandpfDetail_BL;
        public EmployeevpfandpfDetailController(IEmployeevpfandpfDetail_BL EmployeevpfandpfDetail_BL)
        {
            _EmployeevpfandpfDetail_BL = EmployeevpfandpfDetail_BL;
        }

        [HttpPost("CreateEmployeeVpfDetail")]
        public async Task<IActionResult> CreateEmployeeVpfDetail([FromBody] EmployeeVpfDetailDto obj_EmployeeVpfDetailDto)
        {
            if (obj_EmployeeVpfDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeevpfandpfDetail_BL.CreateEmployeeVpfDetail(obj_EmployeeVpfDetailDto);


            if (!result.IsSuccessfulEmployeeVpfDetail)
            {

                return BadRequest(new EmployeeVpfDetailResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeVpfDetailList")]
        public List<EmployeeVpfDetailDto> EmployeeVpfDetailList()
        {
            return _EmployeevpfandpfDetail_BL.EmployeeVpfDetailList();
        }

        [HttpGet("EmployeeVpfDetailById")]

        public async Task<ActionResult<EmployeeVpfDetailDto>> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId)
        {
            var employeeVpfDetailDto = await _EmployeevpfandpfDetail_BL.EmployeeVpfDetailById(guidEmployeeVpfDetailId);
            if (employeeVpfDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeVpfDetailDto);
        }


        [HttpPut("EmployeeVpfDetailUpdate")]
        public async Task<ActionResult> EmployeeVpfDetailUpdate([FromBody] EmployeeVpfDetailDto employeeVpfDetailDto)
        {
            if (employeeVpfDetailDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _EmployeevpfandpfDetail_BL.EmployeeVpfDetailUpdate(employeeVpfDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeVpfDetail")]
        public async Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId)
        {
            var EmployeeVpfDetailToDelet = await _EmployeevpfandpfDetail_BL.DeleteEmployeeVpfDetail(guidEmployeeVpfDetailId);

            return EmployeeVpfDetailToDelet;

        }


    }
}
