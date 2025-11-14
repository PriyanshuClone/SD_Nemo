using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PerquisitesController: ControllerBase
    {
        private readonly IPerquisites_BL _perquisites_BL;
        public PerquisitesController(IPerquisites_BL perquisites_BL)
        {
            _perquisites_BL = perquisites_BL;
        }
            
        // PerquisitesHead

        [HttpPost("CreatePerquisitesHead")]
        public async Task<IActionResult> CreatePerquisitesHead([FromBody] PerquisitesHeadRequestDto perquisitesHeadRequestDto)
        {
            if (perquisitesHeadRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _perquisites_BL.CreatePerquisitesHead(perquisitesHeadRequestDto);

            if (!result.IsSuccessfulPerquisitesHead)
            {
                return BadRequest(new PerquisitesHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("PerquisitesHeadList")]
        public List<PerquisitesHeadRequestDto> PerquisitesHeadList()
        {
            return _perquisites_BL.PerquisitesHeadList();
        }


        [HttpGet("PerquisitesHeadById")]
        public async Task<ActionResult<PerquisitesHeadRequestDto>> PerquisitesHeadById(Guid GuidPerquisitesHeadId)
        {
            var PerquisitesHeadRequestDto = await _perquisites_BL.PerquisitesHeadById(GuidPerquisitesHeadId);
            if (PerquisitesHeadRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (PerquisitesHeadRequestDto);
        }

        [HttpPut("PerquisitesHeadUpdate")]
        public async Task<ActionResult> PerquisitesHeadUpdate([FromBody] PerquisitesHeadRequestDto perquisitesHeadRequestDto)
        {
            await _perquisites_BL.PerquisitesHeadUpdate(perquisitesHeadRequestDto);
            return NoContent();
        }


        [HttpDelete("DeletePerquisitesHead")]
        public async Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId)
        {
            var PerquisitesHeadToDelete = await _perquisites_BL.DeletePerquisitesHead(GuidPerquisitesHeadId);

            return PerquisitesHeadToDelete;
        }

        // Employee Perquisite

        [HttpPost("CreateEmployeePerquisite")]
        public async Task<IActionResult> CreateEmployeePerquisite([FromBody] EmployeePerquisiteRequestDto employeePerquisiteRequestDto)
        {
            if (employeePerquisiteRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _perquisites_BL.CreateEmployeePerquisite(employeePerquisiteRequestDto);

            if (!result.IsSuccessfulEmployeePerquisite)
            {
                return BadRequest(new EmployeePerquisiteResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeePerquisiteList")]
        public List<EmployeePerquisiteRequestDto> EmployeePerquisiteList()
        {
            return _perquisites_BL.EmployeePerquisiteList();
        }


        [HttpGet("EmployeePerquisiteById")]
        public async Task<ActionResult<EmployeePerquisiteRequestDto>> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId)
        {
            var tblEmployeePerquisiteRequestDto = await _perquisites_BL.EmployeePerquisiteById(GuidPerquisitesCalculationId);
            if (tblEmployeePerquisiteRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (tblEmployeePerquisiteRequestDto);
        }

        [HttpPut("EmployeePerquisiteUpdate")]
        public async Task<ActionResult> EmployeePerquisiteUpdate([FromBody] EmployeePerquisiteRequestDto employeePerquisiteRequestDto)
        {
            await _perquisites_BL.EmployeePerquisiteUpdate(employeePerquisiteRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeePerquisite")]
        public async Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId)
        {
            var employeePerquisiteToDelete = await _perquisites_BL.DeleteEmployeePerquisite(GuidPerquisitesCalculationId);

            return employeePerquisiteToDelete;
        }
    }
}
