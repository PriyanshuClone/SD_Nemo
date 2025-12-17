using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;
using System;
using System.Linq;
using System.Threading;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftManagmentController : ControllerBase
    {
        private readonly IShift_BL _shift_BL;
        public ShiftManagmentController(IShift_BL shift_BL)
        {
            _shift_BL = shift_BL;
        }

        [HttpPost("CreateShift")]
        public async Task<IActionResult> CreateShift([FromBody] ShiftDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateShift(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ShiftByBranchID")]
        public async Task<IActionResult> ShiftByBranchID(Guid branchId)
        {
            var report = await _shift_BL.GetShiftReportByBranchAsync(branchId);

            if (report == null)
                return NotFound(new { Message = "Branch not found or no shifts available." });

            return Ok(report);
        }

        [HttpGet("ShiftList")]
        public List<ShiftDto> ShiftList()
        {
            return _shift_BL.ShiftList();
        }

        [HttpGet("ShiftById")]

        public async Task<ActionResult<ShiftDto>> ShiftById(Guid ShiftID)
        {
            var Shift = await _shift_BL.ShiftById(ShiftID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("ShiftUpdate")]
        public async Task<ActionResult> ShiftUpdate([FromBody] ShiftDto shiftDto)
        {
            if (shiftDto.ShiftID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.ShiftUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteShift")]
        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var ShiftToDelet = await _shift_BL.DeleteShift(ShiftID);

            return ShiftToDelet;

        }


        //ShiiftAllocation..................x........................x..........................x.........................x....................................x

        [HttpPost("CreateShiftAllocation")]
        public async Task<IActionResult> CreateShiftAllocation([FromBody] ShiftAllocationDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateShiftAllocation(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpPost("BulkEmployeeshiftInsert")]
        public async Task<IActionResult> BulkEmployeeshiftInsert([FromBody] IEnumerable<ShiftAllocationDto> allocationDtos)
        {
            if (allocationDtos == null || !allocationDtos.Any())
            {
                return BadRequest("No data provided for insertion.");
            }

            await _shift_BL.BulkInsertAsync(allocationDtos);
            return Ok(new { Message = "Bulk Insert Successful", Count = allocationDtos.Count() });
        }





        [HttpGet("ShiftEmployeesShift")]
        public async Task<IActionResult> ShiftEmployeesShift([FromQuery] Guid? shiftId)  // shiftId optional
        {
            var report = await _shift_BL.GetShiftEmployeesAsync(shiftId);

            if (report == null || !report.Any())
                return NotFound(new { Message = "Shift not found or no employees allocated." });

            return Ok(report);
        }

        [HttpGet("ShiftEmployeeStatus")]
        public async Task<IActionResult> GetShiftEmployeeStatus(
            [FromQuery] Guid branchId,
            [FromQuery] Guid? departmentId,
            [FromQuery] Guid? designationId,
            [FromQuery] string status = "allocated")
        {
            if (branchId == Guid.Empty)
            {
                return BadRequest("branchId is required.");
            }

            var normalizedStatus = string.IsNullOrWhiteSpace(status)
                ? "allocated"
                : status.Trim().ToLowerInvariant();

            if (normalizedStatus != "allocated" && normalizedStatus != "unallocated")
            {
                return BadRequest("status must be either 'allocated' or 'unallocated'.");
            }

            var result = await _shift_BL.GetShiftAllocationEmployeesAsync(
                branchId,
                departmentId,
                designationId,
                normalizedStatus);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "No employees found for the specified filters." });
            }

            return Ok(result);
        }



        [HttpGet("ShiftAllocationList")]
        public async Task<IActionResult> ShiftAllocationList(
            [FromQuery] Guid? branchId,
            [FromQuery] Guid? employeeId,
            [FromQuery] DateTime? effectiveFrom,
            [FromQuery] DateTime? effectiveTo,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = int.MaxValue,
            CancellationToken cancellationToken = default)
        {
            var result = await _shift_BL.ShiftAllocationListAsync(
                branchId,
                employeeId,
                effectiveFrom,
                effectiveTo,
                pageNumber,
                pageSize,
                cancellationToken);

            Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
            Response.Headers["X-Page-Number"] = result.PageNumber.ToString();
            Response.Headers["X-Page-Size"] = result.PageSize.ToString();

            return Ok(result.Items);
        }

        [HttpGet("ShiftAllocationById")]

        public async Task<ActionResult<ShiftAllocationResponseDto>> ShiftAllocationById(Guid ShiftAllocationID)
        {
            var Shift = await _shift_BL.ShiftAllocationById(ShiftAllocationID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("ShiftAllocationUpdate")]
        public async Task<ActionResult> ShiftAllocationUpdate([FromBody] ShiftAllocationDto shiftDto)
        {
            if (shiftDto.ShiftAllocationID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.ShiftAllocationUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteShiftAllocation")]
        public async Task<bool> DeleteShiftAllocation(Guid ShiftAllocationID)
        {
            var ShiftToDelet = await _shift_BL.DeleteShiftAllocation(ShiftAllocationID);

            return ShiftToDelet;

        }


        //shiftChangeAndSwap....................x..................................x...................................x.............................x


        [HttpPost("CreateShiftChange")]
        public async Task<IActionResult> CreateShiftChange([FromBody] ShiftChangeAndSwapDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateShiftChange(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ShiftChangeList")]
        public List<ShiftChangeAndSwapResponseDto> ShiftChangeList(Guid EmployeeID)
        {
            return _shift_BL.ShiftChangeList(EmployeeID);
        }

        [HttpGet("ShiftChangesManagerList")]
        public List<ShiftChangeAndSwapResponseDto> ShiftChangesManagerList(Guid EmployeeID)
        {
            return _shift_BL.ShiftChangesManagerList(EmployeeID);
        }

        [HttpGet("ShiftChangeById")]

        public async Task<ActionResult<ShiftChangeAndSwapResponseDto>> ShiftChangeById(Guid ShiftChangeAndSwapId)
        {
            var Shift = await _shift_BL.ShiftChangeById(ShiftChangeAndSwapId);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("ShiftChangeUpdate")]
        public async Task<ActionResult> ShiftChangeUpdate([FromBody] ShiftChangeAndSwapDto shiftDto)
        {
            if (shiftDto.ShiftChangeAndSwapId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.ShiftChangeUpdate(shiftDto);
            return NoContent();
        }

        [HttpGet("ShiftAllocationByemployeeId")]
        public async Task<IActionResult> ShiftAllocationByemployeeId(Guid employeeId)
        {
            var result = await _shift_BL.GetLastShiftAllocationWithDetails(employeeId);

            if (result == null)
                return NotFound(new { Message = "No shift allocation found for this employee" });

            return Ok(result);
        }

        [HttpDelete("DeleteShiftChange")]
        public async Task<bool> DeleteShiftChange(Guid ShiftChangeID)
        {
            var ShiftToDelet = await _shift_BL.DeleteShiftChange(ShiftChangeID);

            return ShiftToDelet;

        }




        //OvertimeBranchSetting.............................x.......................................x.......................................x.......................................x

        [HttpPost("CreateBranchOverTimeSetting")]
        public async Task<IActionResult> CreateBranchOverTimeSetting([FromBody] BranchOvertimeSettingDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateBranchOverTimeSetting(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BranchOverTimeSettingList")]
        public List<BranchOvertimeSettingDto> BranchOverTimeSettingList(Guid BranchID)
        {
            return _shift_BL.BranchOverTimeSettingList(BranchID);
        }

        [HttpGet("BranchOverTimeSettingById")]

        public async Task<ActionResult<BranchOvertimeSettingDto>> BranchOverTimeSettingById(Guid BranchOvertimeSettingID)
        {
            var Shift = await _shift_BL.BranchOverTimeSettingById(BranchOvertimeSettingID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("BranchOverTimeSettingUpdate")]
        public async Task<ActionResult> BranchOverTimeSettingUpdate([FromBody] BranchOvertimeSettingDto shiftDto)
        {
            if (shiftDto.BranchOvertimeSettingID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.BranchOverTimeSettingUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteBranchOverTimeSetting")]
        public async Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID)
        {
            var ShiftToDelet = await _shift_BL.DeleteBranchOverTimeSetting(BranchOvertimeSettingID);

            return ShiftToDelet;

        }




        //EmployeeAttedneceModuleSetup........................x........................................x...........................................x...................................................x


        [HttpPost("CreateEmployeeAttendanceSetup")]
        public async Task<IActionResult> CreateEmployeeAttendanceSetup([FromBody] EmployeeAttendanceSetupDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateEmployeeAttendanceSetup(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }




        [HttpGet("EmployeeAttendanceSetupList")]
        public List<EmployeeAttendanceSetupDto> EmployeeAttendanceSetupList(Guid EmployeeID)
        {
            return _shift_BL.EmployeeAttendanceSetupList(EmployeeID);
        }

        [HttpGet("EmployeeAttendanceSetupById")]

        public async Task<ActionResult<EmployeeAttendanceSetupDto>> EmployeeAttendanceSetupById(Guid EmployeeAttendanceSetupID)
        {
            var Shift = await _shift_BL.EmployeeAttendanceSetupById(EmployeeAttendanceSetupID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("EmployeeAttendanceSetupUpdate")]
        public async Task<ActionResult> EmployeeAttendanceSetupUpdate([FromBody] EmployeeAttendanceSetupDto shiftDto)
        {
            if (shiftDto.EmployeeAttendanceSetupID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.EmployeeAttendanceSetupUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeAttendanceSetup")]
        public async Task<bool> DeleteEmployeeAttendanceSetup(Guid EmployeeAttendanceSetupID)
        {
            var ShiftToDelet = await _shift_BL.DeleteEmployeeAttendanceSetup(EmployeeAttendanceSetupID);

            return ShiftToDelet;

        }


        //OverTimeDailyDetail..................................x......................................x..................................x........................................x..............x


        [HttpPost("CreateOvertimeDailyDetail")]
        public async Task<IActionResult> CreateOvertimeDailyDetail([FromBody] OvertimeDailyDetailDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateOvertimeDailyDetail(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("OvertimeDailyDetailList")]
        public List<OvertimeDailyDetailDto> OvertimeDailyDetailList()
        {
            return _shift_BL.OvertimeDailyDetailList();
        }

        [HttpGet("OvertimeDailyDetailListById")]

        public async Task<ActionResult<OvertimeDailyDetailDto>> OvertimeDailyDetailListById(Guid OvertimeDailyDetailID)
        {
            var Shift = await _shift_BL.OvertimeDailyDetailListById(OvertimeDailyDetailID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("OvertimeDailyDetailUpdate")]
        public async Task<ActionResult> OvertimeDailyDetailUpdate([FromBody] OvertimeDailyDetailDto shiftDto)
        {
            if (shiftDto.OvertimeDailyDetailID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.OvertimeDailyDetailUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteOvertimeDailyDetail")]
        public async Task<bool> DeleteOvertimeDailyDetail(Guid OvertimeDailyDetailID)
        {
            var ShiftToDelet = await _shift_BL.DeleteOvertimeDailyDetail(OvertimeDailyDetailID);

            return ShiftToDelet;

        }


        [HttpGet("overtimebymanagerId")]
        public async Task<IActionResult> overtimebymanagerId(Guid managerId)
        {
            var overtimeList = await _shift_BL.GetManagerOvertimeAsync(managerId);

            if (overtimeList == null || !overtimeList.Any())
                return NotFound(new { Message = "No overtime records found for this manager." });

            return Ok(overtimeList);
        }

        [HttpPut("UpdateOvertimeRequest")]
        public async Task<IActionResult> UpdateOvertimeRequest([FromBody] OvertimeApprovalUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _shift_BL.UpdateOvertimeRequestAsync(dto);

            if (!result)
                return NotFound(new { Message = "Overtime request not found for given EmployeeID and OvertimeDailyDetailID." });

            return Ok(new { Message = "Overtime request updated successfully." });
        }



        //OverTimeDailyDetail..................................x......................................x..................................x........................................x..............x


        [HttpPost("CreateOvertimeMonthlyDetail")]
        public async Task<IActionResult> CreateOvertimeMonthlyDetail([FromBody] OverTimeMonthlyDetailDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateOvertimeMonthlyDetail(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("OvertimeDailyMonthlyList")]
        public List<OverTimeMonthlyDetailDto> OvertimeMonthlyList()
        {
            return _shift_BL.OvertimeMonthlyList();
        }

        [HttpGet("OvertimeMonthlyDetailListById")]

        public async Task<ActionResult<OverTimeMonthlyDetailDto>> OvertimeMonthlyDetailListById(Guid OverTimeMonthlyDetailID)
        {
            var Shift = await _shift_BL.OvertimeMonthlyDetailListById(OverTimeMonthlyDetailID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("OvertimeMonthlyDetailUpdate")]
        public async Task<ActionResult> OvertimeMonthlyDetailUpdate([FromBody] OverTimeMonthlyDetailDto shiftDto)
        {
            if (shiftDto.OverTimeMonthlyDetailID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.OvertimeMonthlyDetailUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteOvertimeMonthlyDetail")]
        public async Task<bool> DeleteOvertimeMonthlyDetail(Guid OverTimeMonthlyDetailID)
        {
            var ShiftToDelet = await _shift_BL.DeleteOvertimeMonthlyDetail(OverTimeMonthlyDetailID);

            return ShiftToDelet;

        }




        [HttpGet("overtimeMonthlyRecord")]
        public async Task<IActionResult> overtimeMonthlyRecord(Guid branchId, int month, int year)
        {
            var result = await _shift_BL.GetMonthlyOvertimeAsync(branchId, month, year);
            return Ok(result);
        }


        [HttpPost("overtime/bulk-insert")]
        public async Task<IActionResult> BulkInsertOvertime([FromBody] OvertimeBulkInsertRequestDto request)
        {
            if (request == null || !request.MonthlyOvertimeDetails.Any())
                return BadRequest("No overtime data provided.");

            await _shift_BL.BulkInsertOvertimeAsync(request);
            return Ok(new { Message = "Overtime data inserted successfully." });
        }

        [HttpGet("GetOvertimeReport")]
        public async Task<IActionResult> GetOvertimeReport(Guid branchId, string month, string year)
        {
            var result = await _shift_BL.GetOvertimeReportAsync(branchId, month, year);
            if (result == null || !result.Any())
                return NotFound("No overtime records found for given criteria.");

            return Ok(result);
        }



        [HttpDelete("DeleteEmployeeIdMonthYear")]
        public async Task<IActionResult> DeleteEmployeeIdMonthYear(Guid employeeId, string month, string year)
        {
            var result = await _shift_BL.DeleteOvertimeDataAsync(employeeId, month, year);

            if (result)
                return Ok(new { Message = "Overtime records deleted successfully." });
            else
                return NotFound(new { Message = "No records found for the given employee and month/year." });
        }


        //BranchWeeklyOF.........................x..................................x...................................x........................................x.........................x


        [HttpPost("CreateBranchWeeklyOf")]
        public async Task<IActionResult> CreateBranchWeeklyOf([FromBody] BranchWeeklyoffDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateBranchWeeklyOf(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

      

        [HttpGet("BranchWeeklyOfList")]
        public List<BranchWeeklyoffDto> BranchWeeklyOfList()
        {
            return _shift_BL.BranchWeeklyOfList();
        }

        [HttpGet("BranchWeeklyOfById")]

        public async Task<ActionResult<BranchWeeklyoffDto>> BranchWeeklyOfById(Guid BranchWeeklyoffId)
        {
            var Shift = await _shift_BL.BranchWeeklyOfById(BranchWeeklyoffId);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("BranchWeeklyOfUpdate")]
        public async Task<ActionResult> BranchWeeklyOfUpdate([FromBody] BranchWeeklyoffDto shiftDto)
        {
            if (shiftDto.BranchWeeklyoffId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.BranchWeeklyOfUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteBranchWeeklyOf")]
        public async Task<bool> DeleteBranchWeeklyOf(Guid BranchWeeklyoffId)
        {
            var ShiftToDelet = await _shift_BL.DeleteBranchWeeklyOf(BranchWeeklyoffId);

            return ShiftToDelet;

        }


    }
}
