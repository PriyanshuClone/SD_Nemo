using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArrearController : ControllerBase
    {
        private readonly IArrear_BL _Arrear_BL;
        public ArrearController(IArrear_BL Arrear_BL)
        {
            _Arrear_BL = Arrear_BL;
        }

        [HttpPost("CreateArrearMaster")]
        public async Task<IActionResult> CreateArrearMaster([FromBody] ArrearMasterDto obj_ArrearMasterDto)
        {
            if (obj_ArrearMasterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Arrear_BL.CreateArrearMaster(obj_ArrearMasterDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ArrearMasterResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ArrearMasterList")]
        public List<ArrearMasterDto> ArrearMasterList()
        {
            return _Arrear_BL.ArrearMasterList();
        }

        [HttpGet("ArrearMasterById")]

        public async Task<ActionResult<ArrearMasterDto>> ArrearMasterById(Guid ArrearMasterId)
        {
            var Arrear = await _Arrear_BL.ArrearMasterById(ArrearMasterId);
            if (Arrear == null)
            {
                return NotFound("invalid Id");
            }
            return (Arrear);
        }

      



        [HttpPut("ArrearMasterUpdate")]
        public async Task<ActionResult> ArrearMasterUpdate([FromBody] ArrearMasterDto arrearMasterDto)
        {
            if (arrearMasterDto.ArrearMasterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Arrear_BL.ArrearMasterUpdate(arrearMasterDto);
            return NoContent();
        }


        [HttpDelete("DeleteArrearMaster")]
        public async Task<bool> DeleteArrearMaster(Guid ArrearMasterId)
        {
            var ArrearToDelet = await _Arrear_BL.DeleteArrearMaster(ArrearMasterId);

            return ArrearToDelet;

        }


      

        [HttpGet("GetFilteredCtcList")]
        public async Task<IActionResult> GetFilteredCtcList(int fromMonth, int fromYear, int toMonth, int toYear)
        {
            var ctcMonthList = await _Arrear_BL.GetEmployeeCtcMonthList(fromMonth, fromYear, toMonth, toYear);

            if (ctcMonthList == null || !ctcMonthList.Any())
                return NotFound("No records found.");

            return Ok(ctcMonthList);
        }

        [HttpPost("GetEmployeeFullDetails")]
        public async Task<IActionResult> GetEmployeeFullDetails([FromBody] List<EmployeeRequestDto> employeeRequests)
        {
            var result = await _Arrear_BL.GetEmployeeFullDetails(employeeRequests);

            if (result == null || !result.Any())
                return NotFound("No data found for the provided employees and months");

            return Ok(result);
        }




        [HttpPost("bulkArrearcreate")]
        public async Task<IActionResult> bulkArrearcreate([FromBody] BulkEmployeeArrearDto bulkDto)
        {
            if (bulkDto?.EmployeeArrears == null || !bulkDto.EmployeeArrears.Any())
                return BadRequest("No employee arrears provided.");

            await _Arrear_BL.AddBulkEmployeeArrearsAsync(bulkDto);
            return Ok(new { Message = "Employee arrears created successfully" });
        }






        [HttpGet("ArrearReport")]
        public async Task<IActionResult> ArrearReport(
     [FromQuery] Guid? branchId,
     [FromQuery] Guid? departmentId,
     [FromQuery] Guid? designationId,
     [FromQuery] Guid? financialYearId,
     [FromQuery] Guid? arrearMasterId,
     [FromQuery] DateTime? fromDate,
     [FromQuery] DateTime? toDate)
        {
            var result = await _Arrear_BL.GetEmployeeArrearsAsync(
                branchId, departmentId, designationId,
                financialYearId, arrearMasterId,
                fromDate, toDate);

            return Ok(result);
        }



    }
}
