using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollController : ControllerBase
    {
        private static IPayRoll_BL _payroll_BL;
        public PayRollController(IPayRoll_BL payroll_BL)
        {
            _payroll_BL = payroll_BL;
        }

        // EmployeeEsiDetail

        [HttpPost("CreateEmployeeEsiDetail")]
        public async Task<IActionResult> CreateEmployeeEsiDetail([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {
            if (employeeEsiDetailRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeEsiDetail(employeeEsiDetailRequestDto);

            if (!result.IsSuccessfulEmployeeEsiDetail)
            {

                return BadRequest(new EmployeeEsiDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeEsiDetailsList")]
        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            return _payroll_BL.EmployeeEsiDetailsList();
        }


        [HttpGet("EmployeeEsiDetailsById")]

        public async Task<ActionResult<EmployeeEsiDetailRequestDto>> EmployeeEsiDetailsById(Guid GuidEmployeeId)
        {
            var employeeEsiDetailRequestDto = await _payroll_BL.EmployeeEsiDetailsById(GuidEmployeeId);
            if (employeeEsiDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeEsiDetailRequestDto);
        }

        [HttpPut("EmployeeEsiDetailUpdate")]
        public async Task<ActionResult> EmployeeEsiDetailUpdate([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {

            await _payroll_BL.EmployeeEsiDetailUpdate(employeeEsiDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeEsiDetail")]
        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeId)
        {
            var employeeEsiDetailToDelete = await _payroll_BL.DeleteEmployeeEsiDetail(GuidEmployeeId);

            return employeeEsiDetailToDelete;
        }


        // EmployeeCtc


        [HttpPost("CreateEmployeeCtc")]
        public async Task<IActionResult> CreateEmployeeCtc([FromBody] EmployeeCtcRequestDto employeeCtcRequestDto)
        {
            if (employeeCtcRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeCtc(employeeCtcRequestDto);

            if (!result.IsSuccessfulEmployeeCtc)
            {

                return BadRequest(new EmployeeCtcResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeCtcList")]
        public List<EmployeeCtcRequestDto> EmployeeCtcList()
        {
            return _payroll_BL.EmployeeCtcList();
        }


        [HttpGet("EmployeeCtcById")]
        public async Task<ActionResult<EmployeeCtcRequestDto>> EmployeeCtcById(Guid GuidEmployeeId)
        {
            var employeeCtcRequestDto = await _payroll_BL.EmployeeCtcById(GuidEmployeeId);
            if (employeeCtcRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeCtcRequestDto);
        }

        [HttpPut("EmployeeCtcUpdate")]
        public async Task<ActionResult> EmployeeCtcUpdate([FromBody] EmployeeCtcRequestDto employeeCtcRequestDto)
        {

            await _payroll_BL.EmployeeCtcUpdate(employeeCtcRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeCtc")]
        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var employeeCtcToDelete = await _payroll_BL.DeleteEmployeeCtc(GuidEmployeeId);

            return employeeCtcToDelete;
        }

        // EmployeeCtcDetail

        [HttpPost("CreateEmployeeCtcDetail")]
        public async Task<IActionResult> CreateEmployeeCtcDetail([FromBody] EmployeeCtcDetailRequestDto employeeCtcDetailRequestDto)
        {
            if (employeeCtcDetailRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeCtcDetail(employeeCtcDetailRequestDto);

            if (!result.IsSuccessfulEmployeeCtcDetail)
            {

                return BadRequest(new EmployeeCtcDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeCtcDetailList")]
        public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        {
            return _payroll_BL.EmployeeCtcDetailList();
        }


        [HttpGet("EmployeeCtcDetailById")]
        public async Task<ActionResult<EmployeeCtcDetailFeildResponseDto>> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            var employeeCtcDetailRequestDto = await _payroll_BL.EmployeeCtcDetailById(GuidEmployeeId);
            if (employeeCtcDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeCtcDetailRequestDto);
        }

        [HttpPut("EmployeeCtcDetailUpdate")]
        public async Task<ActionResult> EmployeeCtcDetailUpdate([FromBody] EmployeeCtcDetailRequestDto employeeCtcDetailRequestDto)
        {

            await _payroll_BL.EmployeeCtcDetailUpdate(employeeCtcDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeCtcDetail")]
        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var employeeCtcDetailToDelete = await _payroll_BL.DeleteEmployeeCtcDetail(GuidEmployeeId);

            return employeeCtcDetailToDelete;
        }


        // CtcCommon

        //[HttpPost("CreateEmployeeCtcCommon")]
        //public async Task<IActionResult> CreateEmployeeCtcCommon([FromBody] CtcCommon employeeCtcRequestDto)
        //{
        //    if (employeeCtcRequestDto == null || !ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var result = await _payroll_BL.CreateEmployeeCtcCommon(employeeCtcRequestDto);

        //    //if (!result.IsSuccessfulEmployeeCtc)
        //    //{

        //    //    return BadRequest(new EmployeeCtcResponseDto { Errors = result.Errors });
        //    //}

        //    return StatusCode(200);
        //}

        

        // EmployeeAllowedLeaves

        [HttpPost("CreateEmployeeAllowedLeaves")]
        public async Task<IActionResult> CreateEmployeeAllowedLeaves([FromBody] EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto)
        {
            if (employeeAllowedLeavesRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeAllowedLeaves(employeeAllowedLeavesRequestDto);

            if (!result.IsSuccessfulEmployeeAllowedLeaves)
            {

                return BadRequest(new EmployeeAllowedLeavesResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("CreateEmployeeAllowedLeavesList")]
        public List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList()
        {
            return _payroll_BL.EmployeeAllowedLeavesList();

        }


        [HttpGet("EmployeeAllowedLeavesById")]

        public async Task<ActionResult<EmployeeAllowedLeavesRequestDto>> EmployeeAllowedLeavesById(Guid EmployeeAllowedLeavesId)
        {
            var employeeAllowedLeavesRequestDto = await _payroll_BL.EmployeeAllowedLeavesById(EmployeeAllowedLeavesId);
            if (employeeAllowedLeavesRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeAllowedLeavesRequestDto);
        }

        [HttpPut("EmployeeAllowedLeavesUpdate")]
        public async Task<ActionResult> EmployeeAllowedLeavesUpdate([FromBody] EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto)
        {

            await _payroll_BL.EmployeeAllowedLeavesUpdate(employeeAllowedLeavesRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeAllowedLeaves")]
        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid EmployeeAllowedLeavesId)
        {
            var employeeAllowedLeavesToDelete = await _payroll_BL.DeleteEmployeeAllowedLeaves(EmployeeAllowedLeavesId);

            return employeeAllowedLeavesToDelete;
        }


        // EmployeeLeavesTaken



        [HttpPost("CreateEmployeeLeavesTaken")]
        public async Task<IActionResult> CreateEmployeeLeavesTaken([FromBody] EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto)
        {
            if (employeeLeavesTakenRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeLeavesTaken(employeeLeavesTakenRequestDto);

            if (!result.IsSuccessfulEmployeeLeavesTaken)
            {
                return BadRequest(new EmployeeLeavesTakenResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeLeavesTakenList")]
        public List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList()
        {
            return _payroll_BL.EmployeeLeavesTakenList();

        }



        [HttpGet("EmployeeLeavesTakenById")]

        public async Task<ActionResult<EmployeeLeavesTakenRequestDto>> EmployeeLeavesTakenById(Guid EmployeeLeavesTakenId)
        {
            var employeeLeavesTakenRequestDto = await _payroll_BL.EmployeeLeavesTakenById(EmployeeLeavesTakenId);
            if (employeeLeavesTakenRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeLeavesTakenRequestDto);
        }


        [HttpPut("EmployeeLeavesTakenUpdate")]
        public async Task<ActionResult> EmployeeLeavesTakenUpdate([FromBody] EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto)
        {

            await _payroll_BL.EmployeeLeavesTakenUpdate(employeeLeavesTakenRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeLeavesTaken")]
        public async Task<bool> DeleteEmployeeLeavesTaken(Guid EmployeeLeavesTakenId)
        {
            var employeeLeavesTakenToDelete = await _payroll_BL.DeleteEmployeeLeavesTaken(EmployeeLeavesTakenId);

            return employeeLeavesTakenToDelete;
        }

        
    }
}
