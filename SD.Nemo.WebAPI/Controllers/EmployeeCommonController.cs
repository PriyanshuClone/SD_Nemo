using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeCommonController : ControllerBase
    {

        private readonly IEmployeeCommon_BL _EmployeeCommon_BL;
        public EmployeeCommonController(IEmployeeCommon_BL EmployeeCommon_BL)
        {
            _EmployeeCommon_BL = EmployeeCommon_BL;
        }

        [HttpPost("CreateEmployeeCommon")]
        public async Task<IActionResult> CreateEmployeeCommon([FromBody] EmployeeCommonDto obj_EmployeeCommonDto)
        {
            if (obj_EmployeeCommonDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeCommon_BL.CreateEmployeeCommon(obj_EmployeeCommonDto);

            if (!result.IsSuccessfulEmployeeCommon)
            {

                return BadRequest(new EmployeeCommonResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }



        [HttpGet("EmployeeBasicDetailAndPersonalList")]
        public List<EmployeePersonalDetailFieldDto> EmployeeBasicDetailAndPersonalList()
        {
            return _EmployeeCommon_BL.EmployeeBasicDetailAndPersonalList();
        }

        //[HttpPost("PostEmployeeBulkInsertion")]
        //public async Task<IActionResult> PostEmployeeBulkInsertion([FromBody] EmployeeCommonDto obj_EmployeeCommonDto)
        //{
        //    if (obj_EmployeeCommonDto == null || !ModelState.IsValid)
        //        return BadRequest();
        //    var result = await _EmployeeCommon_BL.PostEmployeeBulkInsertion(obj_EmployeeCommonDto);


        //    if (!result.IsSuccessfulEmployeeCommon)
        //    {

        //        return BadRequest(new EmployeeCommonResponse { Errors = result.Errors });
        //    }

        //    return StatusCode(200);

        //}


        [AllowAnonymous]
        [HttpPost("PostEmployeeBulkInsertion")]
        public async Task<IActionResult> PostEmployeeBulkInsertion([FromBody] List<EmployeeCommonDto> employeeList)
        {
            if (employeeList == null || !ModelState.IsValid)
                return BadRequest();

            var resultList = await _EmployeeCommon_BL.PostEmployeeBulkInsertion(employeeList);

            return Ok(resultList); 
        }



        [AllowAnonymous]
        [HttpGet("GetAllEmployeeBankAndStatutory")]
        public async Task<IActionResult> GetAllEmployeeBankAndStatutoryAsync()
        {
            var result = await _EmployeeCommon_BL.GetAllEmployeeBankAndStatutoryAsync();
            if (result == null || !result.Any())
                return NotFound("No employee data found.");

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetEmployeeColumns")]
        public async Task<IActionResult> GetEmployeeColumns()
        {
            var columnNames = await _EmployeeCommon_BL.GetEmployeeColumnNamesAsync();
            return Ok(columnNames);
        }







        [HttpPost("CreateEmployeeContactDetail")]
        public async Task<IActionResult> CreateEmployeeContactDetail([FromBody] EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            if (obj_EmployeeContactDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeCommon_BL.CreateEmployeeContactDetail(obj_EmployeeContactDetailDto);


            if (!result.IsSuccessfulEmployeeContactDetail)
            {

                return BadRequest(new EmployeeContactDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

    }
}
