using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeSelfServiceController : ControllerBase
    {
        private readonly IEmployeeSelfservice_BL _employeeSelfservice_BL;

        public EmployeeSelfServiceController(IEmployeeSelfservice_BL employeeSelfservice_BL)
        {
            _employeeSelfservice_BL = employeeSelfservice_BL;
        }



        [HttpGet("GetEmployeeById")]
        public async Task<ActionResult<EmployeeBasicDetail>> GetEmployeeById(Guid employeeId)
        {
            var employee = await _employeeSelfservice_BL.GetEmployeeById(employeeId);

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return Ok(employee);
        }



        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] UpdateEmployeeDTO model)
        {
            if (model == null || model.EmployeeId == Guid.Empty)
            {
                return BadRequest("Invalid data.");
            }

            var result = await _employeeSelfservice_BL.UpdateEmployee(model);
            if (!result)
            {
                return NotFound("Employee not found.");
            }

            return Ok("Employee updated successfully.");
        }


        [HttpPut("UpdateEmployeeFamily")]
        public async Task<IActionResult> UpdateEmployeeFamily([FromBody] EmployeeFamilyUpdatedDTO model)
        {
            if (model == null || model.EmployeeId == Guid.Empty || model.employeefamilyid == Guid.Empty)
            {
                return BadRequest("Invalid input data.");
            }

            var result = await _employeeSelfservice_BL.UpdateEmployeeFamilyDetails(model);

            if (result)
            {
                return Ok(new { message = "Employee family details updated successfully." });
            }
            else
            {
                return NotFound(new { message = "Employee or family member not found." });
            }
        }





        [HttpGet("LastSalaryWithDeductions")]
        public async Task<IActionResult> GetLastSalaryWithDeductions([FromQuery] Guid employeeId)
        {
            var result = await _employeeSelfservice_BL.GetLastSalaryWithDeductionsAsync(employeeId);
            if (result == null)
                return NotFound($"Salary not found for Employee ID {employeeId}.");

            return Ok(result);
        }



        [HttpGet("GetSalarySummary")]
        public async Task<IActionResult> GetSalarySummary([FromQuery] Guid employeeId, [FromQuery] Guid utilityFinancialYearId)
        {
            var result = await _employeeSelfservice_BL.GetSalarySummaryAsync(employeeId, utilityFinancialYearId);
            if (result == null)
                return NotFound("Salary summary not found or invalid financial year format.");

            return Ok(result);
        }

        [HttpGet("GetSalaryBreakup")]
        public async Task<IActionResult> GetSalaryBreakup(Guid employeeId)
        {
            var result = await _employeeSelfservice_BL.GetSalaryBreakupAsync(employeeId);

            if (result == null)
                return NotFound("Active CTC not found for this employee.");

            return Ok(result);
        }




    }
}
