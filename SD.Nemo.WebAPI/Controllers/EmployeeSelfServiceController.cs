using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

    }
}
