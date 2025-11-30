using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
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
    
        /// employe nominee.................x.............................x...............................x..............................x
       

        [HttpPost("CreateEmployeeNominee")]
        public async Task<IActionResult> CreateEmployeeNominee([FromBody] EmployeeNomineeDto obj_EmployeeNomineeDto)
        {
            if (obj_EmployeeNomineeDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeNomineeCommon_BL.CreateEmployeeNominee(obj_EmployeeNomineeDto);


            if (!result.IsSuccessfulEmployeeNominee)
            {

                return BadRequest(new EmployeeNomineeResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeNomineeList")]
        public List<EmployeeNomineeFIeldResponseDto> EmployeeNomineeList()
        {
            return _EmployeeNomineeCommon_BL.EmployeeNomineeList();
        }

        [HttpGet("EmployeeNomineeById")]

        public async Task<ActionResult<EmployeeNomineeFIeldResponseDto>> EmployeeNomineeById(Guid guidEmployeeNomineeById)
        {
            var employeeNomineeDto = await _EmployeeNomineeCommon_BL.EmployeeNomineeById(guidEmployeeNomineeById);
            if (employeeNomineeDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeNomineeDto);
        }



        [HttpGet("EmployeeNomineeByEmployeeId")]
        public async Task<ActionResult<List<EmployeeNomineeFIeldResponseDto>>> EmployeeNomineeByEmployeeId(Guid EmployeeId)
        {
            var employeeNomineeDtoList = await _EmployeeNomineeCommon_BL.EmployeeNomineeByemployeeId(EmployeeId);

            if (employeeNomineeDtoList == null || !employeeNomineeDtoList.Any())
            {
                return NotFound("Invalid Employee ID or No Nominees Found.");
            }
            return Ok(employeeNomineeDtoList);
        }





        [HttpPut("EmployeeNomineeUpdate")]
        public async Task<ActionResult> EmployeeNomineeUpdate([FromBody] EmployeeNomineeDto employeeNomineeDto)
        {
            if (employeeNomineeDto.EmployeeNomineeId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _EmployeeNomineeCommon_BL.EmployeeNomineeUpdate(employeeNomineeDto);
            return NoContent();
        }


        [HttpDelete("DeleteemployeeNominee")]
        public async Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById)
        {
            var employeeNomineeDtoToDelet = await _EmployeeNomineeCommon_BL.DeleteemployeeNominee(guidEmployeeNomineeById);

            return employeeNomineeDtoToDelet;

        }



       // EmployeeNomineeTypeDto................x.......................x.......................x...........................x....................x..x



         [HttpPost("CreateEmployeeNomineeTypeDto")]
        public async Task<IActionResult> CreateEmployeeNomineeTypeDto([FromBody] EmployeeNomineeTypeDto obj_EmployeeNomineeTypeDto)
        {
            if (obj_EmployeeNomineeTypeDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeeNomineeCommon_BL.CreateEmployeeNomineeTypeDto(obj_EmployeeNomineeTypeDto);


            if (!result.IsSuccessfulEmployeeNomineeType)
            {

                return BadRequest(new EmployeeNomineeTypeResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeNomineeTypeList")]
        public List<EmployeeNomineeTypeDto> EmployeeNomineeTypeList()
        {
            return _EmployeeNomineeCommon_BL.EmployeeNomineeTypeList();
        }

        [HttpGet("EmployeeNomineeTypeById")]

        public async Task<ActionResult<EmployeeNomineeTypeDto>> EmployeeNomineeTypeById(Guid guidEmployeeNomineeTypeById)
        {
            var employeeNomineeTypeDto = await _EmployeeNomineeCommon_BL.EmployeeNomineeTypeById(guidEmployeeNomineeTypeById);
            if (employeeNomineeTypeDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeNomineeTypeDto);
        }


        [HttpPut("EmployeeNomineeTypeUpdate")]
        public async Task<ActionResult> EmployeeNomineeTypeUpdate([FromBody] EmployeeNomineeTypeDto employeeNomineeTypeDto)
        {
            if (employeeNomineeTypeDto.EmployeeNomineeTypeId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _EmployeeNomineeCommon_BL.EmployeeNomineeTypeUpdate(employeeNomineeTypeDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeNomineeType")]
        public async Task<bool> DeleteEmployeeNomineeType(Guid guidEmployeeNomineeTypeById)
        {
            var EmployeeNomineeTypeDtoToDelet = await _EmployeeNomineeCommon_BL.DeleteEmployeeNomineeType(guidEmployeeNomineeTypeById);

            return EmployeeNomineeTypeDtoToDelet;

        }


    }
}
