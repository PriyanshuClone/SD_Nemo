using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeNomineeCommonController : ControllerBase
    {
        private readonly IEmployeeNomineeCommon_BL _EmployeeNomineeCommon_BL;
        public EmployeeNomineeCommonController(IEmployeeNomineeCommon_BL EmployeeNomineeCommon_BL)
        {
            _EmployeeNomineeCommon_BL = EmployeeNomineeCommon_BL;
        }

        [HttpPost("CreateEmployeeNomineeCommon")]
        public async Task<IActionResult> CreateEmployeeNomineeCommon([FromBody] EmployeeNomineeCommonDto obj_EmployeeNomineeCommonDto)
        {
            if (obj_EmployeeNomineeCommonDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeNomineeCommon_BL.CreateEmployeeNomineeCommon(obj_EmployeeNomineeCommonDto);


            if (!result.IsSuccessfulEmployeeNominee)
            {

                return BadRequest(new EmployeeNomineeResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

    }
}
