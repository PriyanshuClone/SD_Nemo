using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService_BL _employeeService_BL;
        public EmployeeController(IEmployeeService_BL employeeService_BL)
        {
            _employeeService_BL = employeeService_BL;
        }


        //[HttpPost("CreateEmployeeBasicDetail")]
        //public async Task<IActionResult> CreateEmployeeBasicDetail([FromBody] EmployeeBasicDetailRequestDto obj_EmployeeBasicDetailRequestDto)
        //{
        //    if (obj_EmployeeBasicDetailRequestDto == null || !ModelState.IsValid)
        //        return BadRequest();
        //    var result = await _employeeService_BL.CreateEmployeeBasicDetail(obj_EmployeeBasicDetailRequestDto);


        //    if (!result.IsSuccessfulEmployeeBasicDetail)
        //    {

        //        return BadRequest(new EmployeeBasicDetailResponseDto { Errors = result.Errors });
        //    }

        //    return StatusCode(200);

        //}








    }

}
