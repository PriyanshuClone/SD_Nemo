using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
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



        [HttpGet("EmployeeVpfDetailListbyEmployeeId")]
        public List<EmployeeVpfDetailDto> EmployeeVpfDetailListbyEmployeeId(Guid EmployeeId)
        {
            return _EmployeevpfandpfDetail_BL.EmployeeVpfDetailListbyEmployeeId(EmployeeId);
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

        [AllowAnonymous]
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



        ////EmployeepfDetailToDelet..................x.................x..................x................................x........................x



       
        

        [HttpPost("CreateEmployeePfDetail")]
        public async Task<IActionResult> CreateEmployeePfDetail([FromBody] EmployeePfDetailDto obj_EmployeePfDetailDto)
        {
            if (obj_EmployeePfDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _EmployeevpfandpfDetail_BL.CreateEmployeePfDetail(obj_EmployeePfDetailDto);


            if (!result.IsSuccessfulEmployeePfDetail)
            {

                return BadRequest(new EmployeePfDetailResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeePfDetailList")]
        public List<EmployeePfDetailDto> EmployeePfDetailList()
        {
            return _EmployeevpfandpfDetail_BL.EmployeePfDetailList();
        }



        [HttpGet("EmployeePfDetailListbyEmployeeId")]
        public List<EmployeePfDetailDto> EmployeePfDetailListbyEmployeeId(Guid EmployeeId)
        {
            return _EmployeevpfandpfDetail_BL.EmployeePfDetailListbyEmployeeId(EmployeeId);
        }



        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeevpfdetailAsync")]
        public async Task<IActionResult> GetAudit_EmployeevpfdetailAsync()
        {
            var employees = await _EmployeevpfandpfDetail_BL.GetAudit_EmployeevpfdetailAsync();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }




        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeepfdetailAsync")]
        public async Task<IActionResult> GetAudit_EmployeepfdetailAsync()
        {
            var employees = await _EmployeevpfandpfDetail_BL.GetAudit_EmployeepfdetailAsync();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }


        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeepfdetailIdAsync")]
        public async Task<IActionResult> GetAudit_Audit_EmployeepfdetailIdAsync(Guid id)
        {
            try
            {
                var employees = await _EmployeevpfandpfDetail_BL.GetAudit_Audit_EmployeepfdetailIdAsync(id);
                if (employees == null)
                {
                    return NotFound("No employees found with employeepfdetails .");
                }
                return Ok(employees);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }



        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeeEsiDetailAsyncIdAsync")]
        public async Task<IActionResult> GetAudit_EmployeeEsiDetailAsyncIdAsync(Guid id)
        {
            try
            {
                var employees = await _EmployeevpfandpfDetail_BL.GetAudit_EmployeeEsiDetailAsyncIdAsync(id);
                if (employees == null)
                {
                    return NotFound("No employees found with employesifdetails .");
                }
                return Ok(employees);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeevpfdetailIdAsync")]
        public async Task<IActionResult> GetAudit_Audit_EmployeevpfdetailIdAsync(Guid id)
        {
            try
            {
                var employees = await _EmployeevpfandpfDetail_BL.GetAudit_Audit_EmployeevpfdetailIdAsync(id);
                if (employees == null)
                {
                    return NotFound("No employees found with employeevpfdetails .");
                }
                return Ok(employees);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }





        [HttpGet("EmployeePfDetailById")]

        public async Task<ActionResult<EmployeePfDetailDto>> EmployeePfDetailById(Guid guidEmployeePfDetailId)
        {
            var employeePfDetailDto = await _EmployeevpfandpfDetail_BL.EmployeePfDetailById(guidEmployeePfDetailId);
            if (employeePfDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeePfDetailDto);
        }

        [AllowAnonymous]
        [HttpPut("EmployeePfDetailUpdate")]
        public async Task<ActionResult> EmployeePfDetailUpdate([FromBody] EmployeePfDetailDto employeePfDetailDto)
        {
            if (employeePfDetailDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _EmployeevpfandpfDetail_BL.EmployeePfDetailUpdate(employeePfDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeePfDetail")]
        public async Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId)
        {
            var EmployeePfDetailToDelet = await _EmployeevpfandpfDetail_BL.DeleteEmployeePfDetail(guidEmployeePfDetailId );

            return EmployeePfDetailToDelet;

        }



    }
}
