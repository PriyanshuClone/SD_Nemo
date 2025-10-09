using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
using static SD.Nemo.DAL.Repositories.AttendenceSource_DL;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendenceSourceController : ControllerBase
    {
        private readonly IAttendenceSource_BL _attendenceSource_BL;

        public AttendenceSourceController(IAttendenceSource_BL attendenceSource_BL)
        {
            _attendenceSource_BL = attendenceSource_BL;

        }

        [AllowAnonymous]
        [HttpPost("AddAttendence")]
        public async Task<ActionResult> AddAttendence([FromBody] AttendenceSourceDto attendenceDto)
        {
            Log.Information("Entering AddAttendence in Controller with request: {@RequestDto}", attendenceDto);
            if (attendenceDto == null)
            {
                return BadRequest("Attendance data is null.");
            }
            Log.Information("Checking for duplicate name: {Name}", attendenceDto.Name);
            var isDuplicate = await _attendenceSource_BL.IsNameDuplicateAsync(attendenceDto.Name);
            if (isDuplicate)
            {
                Log.Error("Duplicate entry detected for name: {Name}.", attendenceDto.Name);
                return Conflict(new { message = " name already exists." });
            }

            Log.Information("Entering _attendenceSource_BL:AddAttendenceAsyn ", attendenceDto);
            await _attendenceSource_BL.AddAttendenceAsync(attendenceDto);

            Log.Information("Successfully added attendance in Business Layer for: {@AttendenceDto}", attendenceDto);
            Log.Information("Exiting AddAttendence in Controller with created details: {@AttendenceDto}", attendenceDto);
            return CreatedAtAction(nameof(GetAttendenceById), new { id = attendenceDto.SourceID }, attendenceDto);
        }

        [AllowAnonymous]
        [HttpGet("GetAttendences")]
        public async Task<ActionResult<IEnumerable<AttendenceSourcesDto>>> GetAttendences()
        {
            Log.Information("Entering GetAttendences in controller .");
            var attendences = await _attendenceSource_BL.GetAttendencesAsync();
            if (attendences == null || !attendences.Any())
            {
                throw new KeyNotFoundException("No records found.");
            }
            Log.Information("Successfully retrieved {Count} leave records from API.");
            Log.Information("Exiting GetAttendences controller method with result: {@Masters}", attendences);
            return Ok(attendences);

        }

        [AllowAnonymous]
        [HttpGet("GetAttendenceById")]
        public async Task<ActionResult<AttendenceSourcesDto>> GetAttendenceById(Guid id)
        {
            Log.Verbose("Entering GetAttendenceById in Controller with request:  {Id}", id);
            var attendence = await _attendenceSource_BL.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                Log.Warning("No record found for SourceID: {Id}", id);
                return NotFound();
            }
            Log.Information("Successfully controller found record: {@Attendence}", attendence);
            return Ok(attendence);
        }


        [AllowAnonymous]
        [HttpPut("UpdateAttendence")]
        public async Task<IActionResult> UpdateAttendence(Guid id, [FromBody] AttendenceSourceDto attendenceDto)
        {
            Log.Verbose("Entering UpdateAttendence with request: {@RequestDto}", attendenceDto);
            if (id != attendenceDto.SourceID)
            {
                return BadRequest();
            }
            await _attendenceSource_BL.UpdateAttendenceAsync(id, attendenceDto);
            Log.Information("Successfully found record: {@Attendence}", attendenceDto);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpDelete("DeleteAttendence")]
        public async Task<IActionResult> DeleteAttendence(Guid id)
        {
            Log.Verbose("Querying database with SourceID: {Id}", id);
            await _attendenceSource_BL.DeleteAttendenceAsync(id);
            Log.Information("Successfully found record: {@Attendence}", id);
            return NoContent();
        }

        // EmployeeAttendanceSource

        [AllowAnonymous]
        [HttpGet("GetEmployeeAttendanceSource")]
        public async Task<IActionResult> GetEmployeeAttendanceSource()
        {
            var data = await _attendenceSource_BL.GetAllEmployeeAttendanceSourcesAsync();
            return Ok(data);
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeAttendanceSourceByEmployeeId")]
        public async Task<IActionResult> GetEmployeeAttendanceSourceByEmployeeId(Guid employeeId)
        {
            var data = await _attendenceSource_BL.GetEmployeeAttendanceSourcesByEmployeeIdAsync(employeeId);
            if (data == null || !data.Any())
            {
                return NotFound($"No attendance sources found for EmployeeId: {employeeId}");
            }
            return Ok(data);
        }

        ///////Employee movement Api controller 
        [AllowAnonymous]
        [HttpPost("CreateMovement")]
        public async Task<IActionResult> CreateMovementAsyncs([FromBody] EmployeeMovementDto movementDto)
        {
            if (movementDto == null)
            {
                return BadRequest("Movement data is required.");
            }

            await _attendenceSource_BL.CreateMovementAsync(movementDto);
            return new JsonResult(new { Message = "Movement created successfully." });
        }


        [AllowAnonymous]
        [HttpPost("CreateMovementEss")]
        public async Task<IActionResult> CreateMovement([FromBody] EmployeeMovementDto movementDto)
        {
            if (movementDto == null)
            {
                return BadRequest("Movement data is required.");
            }

            await _attendenceSource_BL.CreateMovementAsync(movementDto);
            return new JsonResult(new { Message = "Movement created successfully." });
        }


        [AllowAnonymous]
        [HttpPost("CreatePolicy")]
         public async Task<IActionResult> CreatePolicy([FromBody] AttendencePolicy policy)
        {
            if (policy == null)
                return BadRequest("Policy cannot be null");

            var created = await _attendenceSource_BL.AddPolicyAsync(policy);
            return Ok(created);
        }


        [AllowAnonymous]
        [HttpGet("GetPolicies")]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await _attendenceSource_BL.GetPoliciesAsync();
            return Ok(policies);
        }


        [AllowAnonymous]
        [HttpGet("EvaluateAttendance")]
        public async Task<IActionResult> EvaluateAttendance([FromQuery] DateTime date)
        {
            try
            {
                var data = await _attendenceSource_BL.EvaluateAttendance(date);

                if (data == null || !data.Any())
                    return NotFound("No attendance records found for this date.");

                return Ok(data); 
            }
            catch (Exception ex)
            {


                return StatusCode(500, new
                {
                    Message = "An error occurred while evaluating attendance.",
                    Error = ex.Message
                });
            }
        }


        [AllowAnonymous]
        [HttpGet("EvaluateMonthlyAttendance")]
        public async Task<IActionResult> EvaluateMonthlyAttendance([FromQuery] Guid employeeId, [FromQuery] int month,[FromQuery] int year)
        {
            try
            {
                var data = await _attendenceSource_BL.EvaluateMonthlyAttendanceByEmployee(employeeId, month,year);

                if (data == null || !data.Any())
                    return NotFound("No attendance records found for this date.");

                return Ok(data);
            }
            catch (Exception ex)
            {


                return StatusCode(500, new
                {
                    Message = "An error occurred while evaluating attendance.",
                    Error = ex.Message
                });
            }
        }


        [AllowAnonymous]
        [HttpPost("EvaluateAttendancePost")]
        public async Task<IActionResult> EvaluateAttendancePost([FromBody] DateDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.EvaluateAttendance(dto.Date);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        public class DateDto
        {
            public DateTime Date { get; set; }
        }

        [HttpGet("by-employee/{employeeId}")]
        public async Task<IActionResult> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return BadRequest("Invalid Employee ID.");
            }

            List<EmployeeMovementDto> movements = await _attendenceSource_BL.GetMovementsByEmployeeIdAsync(employeeId);
            if (movements == null || movements.Count == 0)
            {
                throw new KeyNotFoundException("No movements found for this employee.");
            }

            return Ok(movements);

        }

        ///GEtAllMovement

        [HttpGet("GetAllMovements")]

        public async Task<ActionResult<IEnumerable<EmployeeMovementDto>>> GetAllMovementsAsync(Guid? companyBranchId = null)
        {
            var movements = await _attendenceSource_BL.GetAllMovementsAsync(companyBranchId);
            if (movements == null || !movements.Any())
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(movements);
        }


        [HttpGet("GetAllMovementss")]

        public async Task<ActionResult<IEnumerable<Employeeselfmomentdto>>> GetAllMovementsAsyncc()
        {
            var movements = await _attendenceSource_BL.GetAllMovementsAsyncc();
            if (movements == null || !movements.Any())
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(movements);
        }




        //GetEmployeeRegisterMovements
        [AllowAnonymous]
        [HttpGet("GetEmployeeRegisterMovements")]
        public async Task<IActionResult> GetEmployeeRegisterMovementsAsync(DateTime startDate, DateTime endDate)
        {

            List<EmployeeMovemenetRegisterDto> movements = await _attendenceSource_BL.EmployeeMovementRegister(startDate, endDate);
            if (movements == null || movements.Count == 0)
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(movements);
        }





        //EmployeeDaily Summary
        [AllowAnonymous]
        [HttpGet("GetEmployeeMovementSummary")]
        public async Task<ActionResult<List<EmployeeMovemenetRegisterDto>>> GetEmployeeMovementSummary(Guid? companyBranchId = null)
        {

            var employeeMovements = await _attendenceSource_BL.GetEmployeeMovementSummary(companyBranchId);

            if (employeeMovements == null || !employeeMovements.Any())
            {
                throw new KeyNotFoundException("No employee movement records found.");
            }

            return Ok(employeeMovements);

        }

        //getmanagerbyid
        [HttpGet("GetEmployeeMovementsByManagerId")]
        public async Task<ActionResult<List<EmployeeMovement>>> GetEmployeeMovementsByManagerId(Guid managerId)
        {

            var employeeMovements = await _attendenceSource_BL.GetEmployeeMovementsByManagerIdAsync(managerId);
            if (employeeMovements == null || !employeeMovements.Any())
            {
                throw new KeyNotFoundException("No employee movement records found.");
            }
            return Ok(employeeMovements);

        }

        // Employee master

        [AllowAnonymous]
        [HttpPost("CreateHolidayMaster")]
        public async Task<ActionResult> AddHolidayMaster([FromBody] HolidayMasterDto masterDto)
        {
            if (masterDto == null)
            {
                return BadRequest("Attendance data is null.");
            }
            await _attendenceSource_BL.AddholidayMaster(masterDto);
            return CreatedAtAction(nameof(GetAttendenceById), new { id = masterDto.HolidayId }, masterDto);
        }



        [AllowAnonymous]
        [HttpGet("GetAllHolidayMaster")]
        public async Task<ActionResult<IEnumerable<HolidayMasterDto>>> GetAllHolidaymaster(Guid? companyBranchId = null)
        {
            var master = await _attendenceSource_BL.GetAlHolidayMAsterAsync(companyBranchId);
            if (master == null || !master.Any())
            {
                //return NotFound("No employee movement records found.");
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(master);
        }


        [AllowAnonymous]
        [HttpGet("GetAllHolidayMasterbyid")]
        public async Task<ActionResult<HolidayMasterDto>> GetAllHolidayMasterbyid(Guid id)
        {
            var master = await _attendenceSource_BL.GetAllmasterbyid(id);
            if (master == null)
            {
                throw new KeyNotFoundException("No  records found.");
            }

            return Ok(master);
        }

        [HttpPut("UpdateHolidaymaster")]
        public async Task<IActionResult> UpdateHolidaymaster(Guid id, [FromBody] HolidayMasterDto masterdto)
        {
            if (id != masterdto.HolidayId)
            {
                return BadRequest();
            }
            await _attendenceSource_BL.UpdateHolidayMasterAsync(id, masterdto);
            return Ok(masterdto);
        }


        [HttpDelete("DeleteHoliday")]
        public async Task<IActionResult> DeleteHolidayMaster(Guid id)
        {
            await _attendenceSource_BL.DeleteholidayMaster(id);
            return Ok(new { message = "Holiday record deleted successfully." });
        }


        //RegularizationtypeMaster=====

        [HttpPost("AddRegularizationTypeMaster")]
        public async Task<IActionResult> AddRegularizationTypeMaster([FromBody] RegularizationTypeMasterDto requestDto)
        {
            if (requestDto == null)
                return BadRequest("Invalid data.");

            await _attendenceSource_BL.AddRegularizationTypeMaster(requestDto);
            return Ok(requestDto);

        }


        [AllowAnonymous]
        [HttpPut("UpdateRegularizationmaster")]
        public async Task<IActionResult> UpdateRegularizationmaster(Guid id, [FromBody] RegularizationTypeMasterDto requestDto)
        {
            if (id != requestDto.RegularizationTypeId)
            {
                return BadRequest();
            }
            await _attendenceSource_BL.UpdateRegularizationMasterAsync(id, requestDto);
            return Ok(requestDto);
        }



        [AllowAnonymous]
        [HttpGet("GetRegularizationTypeMasterbyid")]
        public async Task<IActionResult> GetRegularizationTypeMasterbyid(Guid id)
        {
            var regularizationTypes = await _attendenceSource_BL.GetARegularizationTypeMasterid(id);
            return Ok(regularizationTypes);
        }



        [AllowAnonymous]
        [HttpGet("GetRegularizationTypeMaster")]
        public async Task<IActionResult> GetRegularizationTypeMaster()
        {
            var regularizationTypes = await _attendenceSource_BL.GetRegularizationTypeMaster();
            if (regularizationTypes == null || !regularizationTypes.Any())
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(regularizationTypes);
        }



        //Attendence RegularizationRequest




        [HttpPost("CreateAttendenceRegularizationRequest")]
        public async Task<ActionResult> AddRegularizationRequest([FromBody] AttendanceRegularizationRequestsDto requestDto)
        {
            if (requestDto == null)
            {
                return BadRequest("Attendance data is null.");
            }

            await _attendenceSource_BL.AddRegularizationRequest(requestDto);
            return CreatedAtAction("AddRegularizationRequest", new { id = requestDto.RegularizationRequestId }, requestDto);
        }


        //AttendenceModuleSetup
        [AllowAnonymous]
        [HttpPost("CreateAttendanceSetup")]
        public async Task<IActionResult> CreateAttendanceSetup([FromBody] AttendanceSetupDto dto)
        {
            try
            {
                Log.Information("Calling _attendenceSource_BL.AddAttendanceSetupAsync for: {@AttendanceSetupDto}", dto);
                await _attendenceSource_BL.AddAttendanceSetupAsync(dto);

                Log.Information("Successfully created AttendanceSetup for: {@AttendanceSetupDto}", dto);
                return Ok(dto);
            }
            catch (DbUpdateException ex)
            {
                Log.Error(ex, "Error occurred while creating AttendanceSetup for: {@AttendanceSetupDto}", dto);
                return BadRequest(new { error = ex.InnerException?.Message ?? ex.Message });
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAttendanceSetupById")]
        public async Task<IActionResult> GetAttendanceSetupById(Guid id)
        {
            try
            {
                var setupDto = await _attendenceSource_BL.GetAttendanceSetupByIdAsync(id);
                return Ok(setupDto);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPut("UpdateAttendanceSetup")]
        public async Task<IActionResult> UpdateAttendanceSetup(Guid id, [FromBody] AttendanceSetupDto attendanceSetup)
        {
            await _attendenceSource_BL.UpdateAttendenceSetup(id, attendanceSetup);
            return Ok(new { message = "Attendance Setup updated successfully." });
        }

        [AllowAnonymous]
        [HttpDelete("DeleteAttendanceSetup")]
        public async Task<IActionResult> DeleteAttendanceSetup(Guid id)
        {
            await _attendenceSource_BL.DeleteAttendanceSetupAsync(id);
            return Ok(new { message = "Attendance Setup deleted successfully." });
        }




        //[HttpGet("GetAllAttendanceSetups")]

        //public async Task<ActionResult<IEnumerable<AttendanceSetupDto>>> GetAllAttendanceSetups()
        //{
        //    var setups = await _attendenceSource_BL.GetAllAttendanceSetupsAsync();
        //    if (setups == null || !setups.Any())
        //    {
        //        throw new KeyNotFoundException("No  records found.");
        //    }
        //    return Ok(setups);
        //}
        [AllowAnonymous]
        [HttpGet("GetAllAttendanceSetups")]
        public async Task<ActionResult<IEnumerable<AttendancebranchSetupDto>>> GetAllAttendanceSetups()
        {
            var setups = await _attendenceSource_BL.GetAllAttendanceSetupsAsync();
            if (setups == null || !setups.Any())
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(setups);
        }



        //LeaveMaster
        [AllowAnonymous]
        [HttpPost("CreateLeaveMaster")]
        public async Task<IActionResult> CreateLeaveMasterAsync([FromBody] Leavemasterdto dto)
        {
            Log.Verbose("Entering CreateLeaveMasterAsync with request: {@RequestDto}", dto);
            await _attendenceSource_BL.AddLeaveMasterAsync(dto);
            Log.Information("Successfully created leave master with details: {@CreatedDto}", dto);
            return Ok(dto);
        }



        [AllowAnonymous]
        [HttpGet("GetAllLeaveMaster")]
        public async Task<ActionResult<IEnumerable<Leavemastersdto>>> GetAllLeaveMasterAsync()
        {
            Log.Verbose("Entering GetAllLeaveMasterAsync controller method.");

            var setups = await _attendenceSource_BL.GetAllLeaveMasterAsync();

            if (setups == null || !setups.Any())
            {
                Log.Warning("No records found in GetAllLeaveMasterAsync.");
                throw new KeyNotFoundException("No records found.");
            }
            Log.Information("Successfully retrieved {Count} leave records from API.");
            Log.Verbose("Exiting GetAllLeaveMasterAsync controller method with result: {@Masters}", setups);

            return Ok(setups);
        }


        [AllowAnonymous]
        [HttpGet("GetAllLeaveMasterbyid")]
        public async Task<ActionResult<Leavemastersdto>> GetAllLeaveMasterbyid(Guid id)
        {
            var master = await _attendenceSource_BL.GetAllLeaveMasterbyid(id);
            if (master == null)
            {
                throw new KeyNotFoundException("No  records found.");

            }

            return Ok(master);
        }

        [AllowAnonymous]
        [HttpPut("Updateleavemaster")]
        public async Task<IActionResult> Updateleavemaster(Guid id, [FromBody] Leavemasterdto masterdto)
        {
            if (id != masterdto.LeavetypeId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateLeaveMasterAsync(id, masterdto);
            return NoContent();
        }

        //leave Setting Master


        [AllowAnonymous]
        [HttpPost("CreateLeaveSettingMaster")]
        public async Task<IActionResult> CreateLeaveSettingMasterAsync([FromBody] LeaveSettingmasterDto dto)
        {
            var errorMessages = new List<string>();
            if (dto.ProbationPeriod < 0)
            {
                errorMessages.Add("Probation period must be a positive integer.");
            }

            if (dto.RegularLeaveAccrual <= 0)
            {
                errorMessages.Add("RegularLeaveAccrual must be greater than 0.");
            }

            if (dto.ProbationLeaveAccrual < 0)
            {
                errorMessages.Add("ProbationLeaveAccrual must be a positive integer.");
            }

            if (dto.AccrualDay < 1 || dto.AccrualDay > 31)
            {
                errorMessages.Add("AccrualDay must be between 1 and 31.");
            }
            if (errorMessages.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed.",
                    errors = errorMessages,
                    input = dto
                });
            }

            try
            {
                await _attendenceSource_BL.AddLeaveSettingMasterAsync(dto);
                return Ok(new { success = true, message = "Leave Setting Master created successfully.", data = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = "An error occurred while processing the request.", error = ex.Message });
            }
        }



        [HttpGet("GetAllLeaveSettingMaster")]
        public async Task<ActionResult<IEnumerable<LeaveSettingmasterDto>>> GetAllLeaveSettingMasterAsync()
        {
            var setups = await _attendenceSource_BL.GetAllLeaveSettingMasterAsync();
            if (setups == null || !setups.Any())
            {

                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(setups);
        }



        [AllowAnonymous]
        [HttpGet("GetAllLeaveSettingsWithBranches")]
        public async Task<IActionResult> GetAllLeaveSettingsWithBranches()
        {
            try
            {
                var result = await _attendenceSource_BL.GetAllLeaveSettingsWithBranchesAsync();
                if (result == null || !result.Any())
                    return NotFound("No leave settings found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAllLeaveSettingMasterbyid")]
        public async Task<IActionResult> GetAllLeaveSettingMasterbyid(Guid id)
        {
            var result = await _attendenceSource_BL.GetLeaveSettingMasterByIdAsync(id);

            if (result == null)
                return NotFound("Leave setting not found.");

            return Ok(result);
        }


        [HttpPut("UpdateleaveSettingmaster")]
        public async Task<IActionResult> Updateleavemaster(Guid id, [FromBody] LeaveSettingmasterDto masterdto)
        {
            if (id != masterdto.LeaveSettingMasterId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateLeaveSettingMasterAsync(id, masterdto);
            return NoContent();
        }


        [HttpDelete("DeleteLeaveSetting")]
        public async Task<IActionResult> DeleteleaveSettingaster(Guid id)
        {
            await _attendenceSource_BL.DeleteLeaveSettingMastersync(id);
            return NoContent();
        }


        //Manager Approvel 
        [HttpGet]
        [Route("GetAllManagerApprovel")]

        public async Task<IActionResult> GetManagerApprovel()

        {
            try
            {
                var result = await _attendenceSource_BL.GetManagerApprovel();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        //Employee Dashboard
        [HttpGet]
        [Route("GetAllEmployeedashboard")]
        public async Task<IActionResult> GetAlllEmployeeDashboard()
        {
            try
            {
                var result = await _attendenceSource_BL.GetAllEmployeedashboard();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        //leave request Status
        [HttpPost("CreateLeaveRequestStatus")]
        public async Task<IActionResult> CreateLeaveRequestAsync([FromBody] LeaveStatusRequestDto dto)
        {
            try
            {
                await _attendenceSource_BL.AddLeaveRequestAsync(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost("AddLeaveApply")]
        public async Task<IActionResult> AddLeaveApply([FromBody] LeaveapplyDto leaveDto)
        {
            if (leaveDto == null)
                return BadRequest("Invalid leave application data");

            await _attendenceSource_BL.AddleaveApply(leaveDto);
            return Ok(new { message = "Leave application submitted successfully" });
        }




        [HttpGet("GetAllLeaveApply")]
        public async Task<IActionResult> GetAllLeaveApply()
        {
            var leaveApplications = await _attendenceSource_BL.GetAllLeaveApply();
            return Ok(leaveApplications);
        }



        [HttpGet("LeaveApplyId")]
        public async Task<IActionResult> GetLeaveById(Guid LeaveApplyId)
        {
            var leaveApplication = await _attendenceSource_BL.GetAllLeaveApply(LeaveApplyId);
            if (leaveApplication == null)
                return NotFound("Leave application not found.");

            return Ok(leaveApplication);
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeLeaveDetails")]
        public async Task<IActionResult> GetEmployeeLeaveDetails(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                return BadRequest("Invalid Employee ID.");
            }

            var leaveDetails = await _attendenceSource_BL.GetEmployeeLeaveDetails(employeeId);

            if (leaveDetails == null || !leaveDetails.Any())
            {
                return NotFound("No leave records found for the given Employee ID.");
            }

            return Ok(leaveDetails);
        }


        [AllowAnonymous]
        [HttpPost("AddLeaveDetails")]
        public async Task<IActionResult> AddLeaveDetails(EmployeeleavedetailDto dto)
        {
            await _attendenceSource_BL.AddLeaveDetail(dto);
            return Ok(new { message = "Leave detail added successfully." });
        }

        [AllowAnonymous]
        [HttpGet("GetAllLeavesDetails")]
        public async Task<IActionResult> GetAllLeavesDetails()
        {
            var result = await _attendenceSource_BL.GetAllLeaveDetails();
            return Ok(result);
        }


        [AllowAnonymous]
        [HttpGet("GetAllLeavesDetailsbyemployeeid")]
        public async Task<IActionResult> GetAllLeavesDetailsbyemployeeid(Guid Employeeid)
        {
            var result = await _attendenceSource_BL.GetAllLeavedetailsbyEmployeeid(Employeeid);
            return Ok(result);
        }


        [AllowAnonymous]
        [HttpPut("UpdateleaveApplyRequestStatus")]
        public async Task<IActionResult> UpdateleaveApplyRequestStatus(Guid id, [FromBody] string status)
        {
            bool updated = await _attendenceSource_BL.UpdateLoanRequestStatusAsync(id, status);

            if (!updated)
            {
                return NotFound(new { message = "leave request not found or update failed." });
            }

            return Ok(new { message = "leave request status updated successfully." });
        }


        ///manager/
        [AllowAnonymous]

        [HttpGet("GetleaveApplyRequestsByManager")]
        public async Task<IActionResult> GetleaveApplyRequestsByManager(Guid managerId)
        {
            var result = await _attendenceSource_BL.GetleaveRequestsByManagerIdAsync(managerId);
            return Ok(result);
        }




        [AllowAnonymous]

        [HttpGet("GetAllleaveAction")]
        public async Task<IActionResult> GetAllLeaveAction()
        {
            var result = await _attendenceSource_BL.GetAllLeaveAction();
            return Ok(result);
        }


        //---------------------------------------------------
        [AllowAnonymous]
        [HttpPost("apply")]
        public async Task<IActionResult> ApplyLeave([FromBody] LeaveapplyDto dto, Guid financialYearId)
        {
            try
            {
                var requestStatus = await _attendenceSource_BL.AddLeaveApplyAsync(dto, financialYearId);

                return Ok(new
                {
                    Message = "Leave Applied Successfully",
                    Status = requestStatus
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPost("accrue-monthly")]
        public async Task<IActionResult> AccrueMonthlyLeaves(Guid financialYearId)
        {
            try
            {
                await _attendenceSource_BL.AccrueMonthlyLeavesAsync(financialYearId);
                return Ok(new { Message = "Monthly leaves accrued successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("carry-forward")]
        public async Task<IActionResult> CarryForwardLeaves(Guid previousFinancialYearId, Guid newFinancialYearId)
        {
            try
            {
                await _attendenceSource_BL.CarryForwardLeavesAsync(previousFinancialYearId, newFinancialYearId);
                return Ok(new { Message = "Carry forward completed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAttendanceSummaary")]
        public async Task<IActionResult> GetAttendanceSummaary(Guid employeeId, string month, string year)
        {
            var data = await _attendenceSource_BL.GetEmployeeAttendanceAsync(employeeId, month, year);
            return Ok(data);
        }

        [AllowAnonymous]
        [HttpGet("GetTeamAttendanceSummary")]
        public async Task<IActionResult> GetTeamAttendanceSummary([FromQuery] Guid managerId, [FromQuery] string month, [FromQuery] string year)
        {

            var result = await _attendenceSource_BL.GetTeamAttendanceSummaryAsync(managerId, month, year);
            return Ok(result);

        }

        [AllowAnonymous]
        [HttpPost("SaveEmployeeMonthlyAttendance")]
        public async Task<IActionResult> SaveEmployeeMonthlyAttendance(Guid employeeId, string month, string year, Guid BranchOTSettingID)
        {
            try
            {
                var result = await _attendenceSource_BL.SaveEmployeeAttendanceAsync(employeeId, month, year, BranchOTSettingID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




        [AllowAnonymous]
        [HttpPost("SaveAllEmployeesMonthlyAttendanceParallelAsync")]
        public async Task<IActionResult> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year)
        {
            try
            {
                var result = await _attendenceSource_BL.SaveAllEmployeesMonthlyAttendanceParallelAsync(month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        



        [AllowAnonymous]
        [HttpGet("GetEmployeeMonthlyAttendanceList")]
        public async Task<IActionResult> GetEmployeeMonthlyAttendanceList(Guid employeeId, string month, string year)
        {
            try
            {
                var result = await _attendenceSource_BL.GetEmployeeAttendanceListAsync(employeeId, month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeAndTeamAttendanceList")]
        public async Task<IActionResult> GetEmployeeAndTeamAttendanceList(Guid managerId, string month, string year)
        {
            try
            {
                var result = await _attendenceSource_BL.GetEmployeeAndTeamAttendanceListAsync(managerId, month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAllEmployeeAttendanceListAsync")]
        public async Task<IActionResult> GetAllEmployeeAttendanceListAsync(string month, string year)
        {
            try
            {
                var result = await _attendenceSource_BL.GetAllEmployeeAttendanceListAsync(month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPut("update-leave-count")]
        public async Task<IActionResult> UpdateLeaveCount(Guid employeeId, Guid leaveTypeId, DateTime startDate, DateTime endDate)
        {
            var result = await _attendenceSource_BL.UpdateEmployeeLeaveCountsAsync(employeeId, leaveTypeId, startDate, endDate);

            if (result)
                return Ok("Leave count updated successfully.");
            else
                return NotFound("Leave details not found for this employee.");
        }

        //-----------------------------------------end attendence-----------------

        [AllowAnonymous]
        [HttpPost("RegisterByHr")]
        public async Task<IActionResult> RegisterByHr([FromBody] HrRegisterEmployeeDto model)
        {
            var result = await _attendenceSource_BL.RegisterByHr(model);
            return Ok(new { message = "Employee registered successfully by HR", data = result });
        }


        [AllowAnonymous]
        [HttpPost("RegisterByHrBulk")]
        public async Task<IActionResult> RegisterByHrBulk([FromBody] List<HrRegisterEmployeeDto> models)
        {
            var result = await _attendenceSource_BL.RegisterByHrBulk(models);

            if (result == null || !result.Any())
            {
                return BadRequest(new { message = "No employees were registered", data = result });
            }

            return Ok(new { message = "Employee registered successfully by HR", data = result });
        }



        [AllowAnonymous]
        [HttpGet("GetRegisteredEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _attendenceSource_BL.GetEmployeesAsync();

            var count = employees.Count;

            return Ok(new
            {
                TotalCount = count,
                Employees = employees
            });
        }





        [AllowAnonymous]
        [HttpPost("CreateBasicDetail")]
        public async Task<IActionResult> CreateBasicDetail([FromBody] EmployeeBasicdetaildto basicDetail)
        {
            if (basicDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveBasicDetailAsync(basicDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }

        [AllowAnonymous]
        [HttpGet("GetEmployeebasicDetailsById")]
        public async Task<IActionResult> GetEmployeebasicDetailsById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeBasicDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        [AllowAnonymous]
        [HttpPut("UpdateBasicDetails")]
        public async Task<IActionResult> UpdateBasicDetail(Guid employeeId, [FromBody] EmployeeBasicdetaildto basicDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateBasicDetailTempByEmployeeIdAsync(employeeId, basicDetailDto, modifiedBy);

            return Ok(new { message = "Basic detail update in temp", result });
        }



        [AllowAnonymous]
        [HttpPut("UpdatePersonalDetails")]
        public async Task<IActionResult> UpdatePersonalDetails(Guid employeeId, [FromBody] EmployeePersonalDetailsDto personalDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatepersonalDetailTempByEmployeeIdAsync(employeeId, personalDetailDto, modifiedBy);

            return Ok(new { message = "personal detail update in temp", result });
        }


        [AllowAnonymous]
        [HttpPut("UpdatecontactDetails")]
        public async Task<IActionResult> UpdatecontactDetails(Guid employeeId, [FromBody] EmployeeContactDetailsDto contactDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatecontactDetailTempByEmployeeIdAsync(employeeId, contactDetailDto, modifiedBy);

            return Ok(new { message = "contact detail update in temp", result });
        }



        [AllowAnonymous]
        [HttpPut("UpdateAddressDetails")]
        public async Task<IActionResult> UpdateAddressDetails(Guid employeeId, [FromBody] AddressDetailRequestsDto addressDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateAddressDetailTempByEmployeeIdAsync(employeeId, addressDetailDto, modifiedBy);

            return Ok(new { message = "contact detail update in temp", result });
        }


        [AllowAnonymous]
        [HttpPut("UpdatefamilyDetails")]
        public async Task<IActionResult> UpdatefamilyDetails(Guid employeeId, [FromBody] List<EmployeeFamilyDetailsDto> familyDetailDto)
        {
            if (familyDetailDto == null || !familyDetailDto.Any())
                return BadRequest(new { message = "Family details list cannot be null or empty." });

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateFamilyDetailTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



       [AllowAnonymous]
        [HttpPut("UpdatefamilycontactDetails")]
        public async Task<IActionResult> UpdatefamilycontactDetails(Guid employeeId, [FromBody] List<EmployeeContactDetaalFamilyDto> contactfamilydto)
        {

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateFamilycontactDetailTempByEmployeeIdAsync(employeeId, contactfamilydto, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



        [AllowAnonymous]
        [HttpPut("UpdateidentificationDetails")]
        public async Task<IActionResult> UpdateIdentificationDetails(Guid employeeId, [FromBody] List<EmployeeIdentificationProofsDto> IdentificationProofs)
        {

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(employeeId, IdentificationProofs, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



        //bankdetail--
        [AllowAnonymous]
        [HttpPost("CreateBankDetail")]
        public async Task<IActionResult> CreateBankDetail([FromBody] EmployeeBankDetaelDto bankDetail)
        {
            if (bankDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveBankDetailAsync(bankDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }



        [AllowAnonymous]
        [HttpPut("UpdateBankDetail")]
        public async Task<IActionResult> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateBankDetailTempByEmployeeIdAsync(employeeId, bankDetailDto, modifiedBy);

            return Ok(new { message = "Basic detail update in temp", result });
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeebankDetailsByIdAsync")]
        public async Task<IActionResult> GetEmployeebankDetailsByIdAsync(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeebankDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }




        //employeepersonaldetail--
        [AllowAnonymous]
        [HttpPost("CreateEmployeeDetails")]
        public async Task<IActionResult> CreateEmployeeDetails([FromBody] EmployeeCombinedDetailDto bankDetail)
        {
            if (bankDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeDetailsTempAsync(bankDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }




        [AllowAnonymous]
        [HttpGet("GetEmployeeTempDetails")]
        public async Task<IActionResult> GetEmployeeTempDetails(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeTempDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //employeeeducation
        [AllowAnonymous]
        [HttpPost("Createeducationdetail")]
        public async Task<IActionResult> Createeducationdetail([FromBody] EmployeeEducationDetailsDto educationDetail)
        {
            if (educationDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveeducationDetailTempAsync(educationDetail, submittedBy);

            return Ok(new { message = "EducationDetail saved in temp", batchId });
        }



         [AllowAnonymous]
        [HttpPut("UpdateEducationDetail")]
        public async Task<IActionResult> UpdateEducationDetailTempAsync(  Guid employeeId, [FromBody] EmployeeEducationDetailsDto educationDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEducationDetailTempByEmployeeIdAsync(employeeId,educationDetailDto, modifiedBy);

            return Ok(new { message = "EducationDetail update in temp", result });
        }



        [AllowAnonymous]
        [HttpGet("GetEmployeeeducationDetails")]
        public async Task<IActionResult> GetEmployeeeducationDetails(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeeducationDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //EmployeeStuatorydetail--
        [AllowAnonymous]
        [HttpPost("Createstuatorydetail")]
        public async Task<IActionResult> Createstuatorydetail([FromBody] EmployeeStatutoriesIdentityNoDto statutoryDetail)
        {
            if (statutoryDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveStatutoriesTempAsync(statutoryDetail, submittedBy);

            return Ok(new { message = "Statutories detail saved in temp", batchId });
        }

   

        [AllowAnonymous]
        [HttpPut("UpdateStuatoryDetail")]
        public async Task<IActionResult> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeStatutoriesIdentityNoDto statutoriesDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateStatutoriesTempByEmployeeIdAsync(employeeId, statutoriesDetailDto, modifiedBy);

            return Ok(new { message = "Statutories detail update in temp", result });
        }

        [AllowAnonymous]
        [HttpGet("GetEmployeeStatutoriesById")]
        public async Task<IActionResult> GetEmployeeStatutoriesById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeStatutoriesByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //familydetail---
        [AllowAnonymous]
        [HttpPost("Createfamilydetail")]
        public async Task<IActionResult> Createfamilydetail([FromBody] EmployeeFamilyDetailsDto familyDetail)
        {
            if (familyDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveemployeefamilydetailsTempAsync(familyDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }


        [AllowAnonymous]
        [HttpPut("UpdatefamilyDetail")]
        public async Task<IActionResult> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeFamilyDetailsDto familyDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatefamilyTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);

            return Ok(new { message = "Statutories detail update in temp", result });
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeFamilyDetailsById")]
        public async Task<IActionResult> GetEmployeeFamilyDetailsById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeFamilyDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }



        [AllowAnonymous]
        [HttpGet("GetEmployeeNomineesByIdAsync")]
        public async Task<IActionResult> GetEmployeeNomineesByIdAsync(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeNomineesByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        [AllowAnonymous]
        [HttpPost("Createnomineedetail")]
        public async Task<IActionResult> Createnomineedetail([FromBody] EmployeeNomineesDto nomineeDto)
        {
            if (nomineeDto == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveemployeenomineedetailsTempAsync(nomineeDto, submittedBy);

            return Ok(new { message = "nominee detail saved in temp", batchId });
        }



        //pfpreviousdetail--
        [AllowAnonymous]
        [HttpPost("PfPreviousEmployeeDetails")]
        public async Task<IActionResult> CreatePfPreviousEmployeeDetails([FromBody] PfPreviousEmployeeDetailsDto previousDto)
        {
            if (previousDto == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var employeeid = await _attendenceSource_BL.SavePfPreviousEmployeeDetailsTempAsync(previousDto, submittedBy);

            return Ok(new { message = "PfPreviousEmployeeDetails saved in temp", employeeid });
        }


        [AllowAnonymous]
        [HttpPut("UpdatepfpreviousDetail")]
        public async Task<IActionResult> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, [FromBody] PfPreviousEmployeeDetailsDto previousDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatepfpreviousTempByEmployeeIdAsync(employeeId, previousDto, modifiedBy);

            return Ok(new { message = "pfprevious detail update in temp", result });
        }



        [AllowAnonymous]
        [HttpGet("Getprevioudemployeedetail")]
        public async Task<IActionResult> Getprevioudemployeedetail(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetPfPreviousEmployeeDetailsByIdAsync(employeeId);
            return Ok(pendingBatches);
        }



        //medical
        [AllowAnonymous]
        [HttpPost("Createmedicaldetail")]
        public async Task<IActionResult> Createmedicaldetail([FromBody] EmployeeMedicalDetailDto medicalDetail)
        {
            if (medicalDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeMedicalDetailsTempAsync(medicalDetail, submittedBy);

            return Ok(new { message = "medical detail saved in temp", batchId });
        }



        [AllowAnonymous]
        [HttpPut("UpdateMedicalDetail")]
        public async Task<IActionResult> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeMedicalDetailDto medicaldto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeMedicalDetailsByEmployeeIdAsync(employeeId, medicaldto, modifiedBy);

            return Ok(new { message = "medical detail update in temp", result });
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeMedicalDetailsById")]
        public async Task<IActionResult> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetEmployeeMedicalDetailsByIdAsync(employeeId);
            return Ok(pendingBatches);
        }



        [AllowAnonymous]
        [HttpPost("CreateEmployeeDecelaration")]
        public async Task<IActionResult> CreateEmployeeDecelaration([FromBody] DeclarationAndAgreementDto aggrementDetail)
        {
            if (aggrementDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeDecelarationTempAsync(aggrementDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }



        [AllowAnonymous]
        [HttpPut("UpdateDecelarationDetail")]
        public async Task<IActionResult> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, [FromBody] DeclarationAndAgreementDto declarationDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeDecelarationByEmployeeIdAsync(employeeId, declarationDto, modifiedBy);

            return Ok(new { message = "Decelaration detail update in temp", result });
        }



        [AllowAnonymous]
        [HttpGet("GetDeclarationAndAgreementById")]
        public async Task<IActionResult> GetDeclarationAndAgreementByIdAsync(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetDeclarationAndAgreementByIdAsync(employeeId);
            return Ok(pendingBatches);
        }


        [AllowAnonymous]
        [HttpPost("ApproveEmployee")]
        public async Task<IActionResult> ApproveEmployee(Guid employeeId)
        {
            try
            {
                string approvedBy = "hr@example.com";
                await _attendenceSource_BL.ApproveEmployeeDataAsync(employeeId, approvedBy);
                return Ok(new { message = "Employee approved successfully" });
            }
            catch (DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { message = errorMessage });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }





        [AllowAnonymous]
        [HttpPost("ApproveFamilyContacts")]
        public async Task<IActionResult> ApproveFamilyContacts([FromQuery] Guid employeeFamilyId, string? approvedBy = null)
        {
            if (employeeFamilyId == Guid.Empty)
                return BadRequest("EmployeeFamilyId is required");

            try
            {
                await _attendenceSource_BL.ApproveEmployeeFamilyContacts(employeeFamilyId, approvedBy);
                return Ok(new { Message = "Employee family contacts approved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPost("ApproveEmployeepersonalData")]
        public async Task<IActionResult> ApproveEmployeepersonalData([FromBody] ApproveEmployeeRequestDto request)
        {
            try
            {
                string approvedBy = "hr@example.com";
                await _attendenceSource_BL.ApproveEmployeepersonalDataAsync(request, approvedBy);
                return Ok(new { message = "Employee approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPost("ApproveEmployeebasicdetail")]
        public async Task<IActionResult> ApproveEmployee([FromBody] ApproveEmployeeRequestDto request)
        {
            try
            {
                string approvedBy = "hr@example.com";
                await _attendenceSource_BL.ApproveEmployeeDataAsync(request, approvedBy);
                return Ok(new { message = "Employee approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


//
        [AllowAnonymous]
        [HttpGet("GetDashboardSummaryDistinct")]
        public async Task<IActionResult> GetDashboardSummaryDistinct()
        {
            var result = await _attendenceSource_BL.GetDashboardSummaryDistinctAsync();
            return Ok(result);
        }


        [AllowAnonymous]
        [HttpGet("GetDashboardEmployeeOnboard")]
        public async Task<IActionResult> GetDashboardEmployeeOnboard()
        {
            var result = await _attendenceSource_BL.GetDashboardSummaryFromOnBoardStatusesAsync();
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetHRDashboard")]
        public async Task<IActionResult> GetHRDashboard()
        {
            var result = await _attendenceSource_BL.GetHRDashboardSummaryFromOnBoardStatusesAsync();
            return Ok(result);
        }




        [AllowAnonymous]
        [HttpGet("GetEmployeesByStatusAsync")]
        public async Task<IActionResult> GetEmployeesByStatusAsync(string status)
        {
            var result = await _attendenceSource_BL.GetEmployeesByStatusAsync(status);
            return Ok(result);
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeRecordsbyid")]
        public async Task<IActionResult> GetEmployeeRecordsAsync(string status, Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeRecordsAsync(status, employeeId);
            return Ok(result);
        }



        [AllowAnonymous]
        [HttpPost("RegisterByHrBulkmail")]
        public async Task<IActionResult> RegisterByHrBulkmail([FromBody] List<HrRegisterEmployeeDto> models)
        {
            var result = await _attendenceSource_BL.RegisterByHrBulkAsync(models);
            return Ok(new { message = "Employees registered successfully.", data = result });
        }


        [AllowAnonymous]
        [HttpPost("update-onboarding-status")]
        public async Task<IActionResult> UpdateOnboardingStatus(string email)
        {
            await _attendenceSource_BL.UpdateOnboardingFromBatchAsync(email);
            return Ok("Onboarding status updated successfully.");
        }




        [AllowAnonymous]
        [HttpPost("UpdateOnboardingStatusesByemployeeid")]
        public async Task<IActionResult> UpdateAllOnboardingStatusbyemployeeid(Guid employeeId)
        {
            try
            {
                var summary = await _attendenceSource_BL.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);

                if (summary.TotalUpdated == 0)
                {
                    return NotFound(new
                    {
                        message = "No onboarding statuses were updated. Either no batches found or no matching emails.",
                        summary
                    });
                }

                return Ok(new
                {
                    message = "Onboarding statuses updated successfully for all employees.",
                    summary.Pending,
                    summary.InProgress,
                    summary.Completed,
                    summary.TotalUpdated
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update onboarding statuses.",
                    details = ex.Message
                });
            }
        }




        [AllowAnonymous]
        [HttpPost("UpdateOnboardingStatusesAll")]
        public async Task<IActionResult> UpdateAllOnboardingStatus()
        {
            try
            {
                var summary = await _attendenceSource_BL.UpdateAllOnboardingStatusesFromTempBatchesAsync();

                if (summary.TotalUpdated == 0)
                {
                    return NotFound(new
                    {
                        message = "No onboarding statuses were updated. Either no batches found or no matching emails.",
                        summary
                    });
                }

                return Ok(new
                {
                    message = "Onboarding statuses updated successfully for all employees.",
                    summary.Pending,
                    summary.InProgress,
                    summary.Completed,
                    summary.TotalUpdated
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update onboarding statuses.",
                    details = ex.Message
                });
            }
        }



        [AllowAnonymous]
        [HttpGet("GetEmployeeFormStatusesbyemployeeId")]
        public async Task<IActionResult> GetEmployeeFormStatuses(Guid employeeId)
        {
            var statuses = await _attendenceSource_BL.GetEmployeeFormStatusesAsync(employeeId);
            return Ok(statuses);
        }

        [AllowAnonymous]
        [HttpPost("SaveHRReview")]
        public async Task<IActionResult> SaveHRReview([FromBody] HRReviewRequest request)
        {
            try
            {
                var result = await _attendenceSource_BL.SaveHRReviewAsync(
                    request.EmployeeId,
                    request.Status,
                    request.Remark
                );

                return Ok(result); 
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message }); 
            }
        }

        [AllowAnonymous]
        [HttpGet("GetHRReview")]
        public async Task<IActionResult> GetHRReview(Guid employeeId)
        {
            var review = await _attendenceSource_BL.GetHRReviewAsync(employeeId);

            if (review == null)
                return NotFound("No HR review found for this employee");

            return Ok(review);
        }


        [AllowAnonymous]
        [HttpGet("GetHRReviewstatus")]
        public async Task<IActionResult> GetHRReviewstatus(string status)
        {
            var result = await _attendenceSource_BL.GetHRReview(status);
            return Ok(result);
        }




        [AllowAnonymous]
        [HttpGet("GetEmployeeOnBoardList")]
        public async Task<IActionResult> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null)
        {
            var result = await _attendenceSource_BL.GetEmployeeOnBoardListAsync(byEmployeeId);
            return Ok(result);
        }



        [AllowAnonymous]
        [HttpGet("GetEmployeePolicy")]
        public async Task<IActionResult> GetEmployeePolicy(Guid employeeId, int month, int year)
        {
            try
            {
                var result = await _attendenceSource_BL.GetPolicy(employeeId, month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("createBranchleaveEncashment")]
        public async Task<IActionResult> createBranchleaveEncashment([FromBody] BranchLeaveEncashmentSettingsDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.AddAsync(dto);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPut("updateBranchleaveEncashment")]
        public async Task<IActionResult> updateBranchleaveEncashment([FromBody] BranchLeaveEncashmentSettingDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.UpdateAsync(dto);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }





        [AllowAnonymous]
        [HttpGet("BranchLeaveEncashmentbyid")]
       public async Task<IActionResult> GetById(Guid BranchLeaveId)
        {
            try
            {
                if (BranchLeaveId == Guid.Empty)
                    return BadRequest(new { Message = "Invalid Id" });

                var result = await _attendenceSource_BL.GetByIdAsync(BranchLeaveId);
                if (result == null)
                    return NotFound(new { Success = false, Message = "Record not found" });

                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpGet("BranchLeaveEncashmentlist")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await _attendenceSource_BL.GetAllAsync();
                return Ok(new { Success = true, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }




        [AllowAnonymous]
        [HttpDelete("DeleteLeaveEncashment")]
        public async Task<IActionResult> DeleteLeaveEncashment(Guid BranchLeaveId)
        {
            try
            {
                if (BranchLeaveId == Guid.Empty)
                    return BadRequest(new { Message = "Invalid Id" });
    
                await _attendenceSource_BL.DeleteAsync(BranchLeaveId);
                return Ok(new { Success = true, Message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }



        [AllowAnonymous]
        [HttpPost("AddleaveEncashmentAsync")]
        public async Task<IActionResult> AddleaveEncashmentAsync(EmployeeLeaveEncashmentDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.AddleaveEncashmentAsync(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }



        [HttpPut("UpdateleaveencashmentAsync")]
        public async Task<IActionResult> UpdateleaveencashmentAsync(EmployeeLeaveEncashmentDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.UpdateleaveencashmentAsync(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }





        [HttpDelete("DeleteleaveencashmentAsync")]
        public async Task<IActionResult> DeleteleaveencashmentAsync(Guid EmployeeLeaveEncashmentId)
        {
            try
            {
                var result = await _attendenceSource_BL.DeleteleaveencashmentAsync(EmployeeLeaveEncashmentId);
                if (!result) return NotFound(new { success = false, message = "Record not found" });
                return Ok(new { success = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }




        [HttpGet("GetleaveencashmentByIdAsync")]
        public async Task<IActionResult> GetleaveencashmentByIdAsync(Guid id)
        {
            try
            {
                var result = await _attendenceSource_BL.GetleaveencashmentByIdAsync(id);
                if (result == null) return NotFound(new { success = false, message = "Record not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }



        [HttpGet("GetleaveencashmentAllAsync")]
        public async Task<IActionResult> GetleaveencashmentAllAsync()
        {
            try
            {
                var result = await _attendenceSource_BL.GetleaveencashmentAllAsync();
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }


      

        [AllowAnonymous]
        [HttpPost("AddLeaveYearAsync")]
        public async Task<IActionResult> AddLeaveYearAsync(AddLeaveYearDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.AddLeaveYearAsync(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPut("UpdateleaveyearAsync")]
        public async Task<IActionResult> UpdateleaveyearAsync(LeaveYearDto dto)
        {
            try
            {
                var result = await _attendenceSource_BL.UpdateleaveyearAsync(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpDelete("DeleteleaveyearAsync")]
        public async Task<IActionResult> DeleteleaveyearAsync(Guid LeaveYearId)
        {
            try
            {
                var result = await _attendenceSource_BL.DeleteleaveyearAsync(LeaveYearId);
                if (!result) return NotFound(new { success = false, message = "Record not found" });
                return Ok(new { success = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("GetleaveyearByIdAsync")]
        public async Task<IActionResult> GetleaveyearByIdAsync(Guid leaveYearId)
        {
            try
            {
                var result = await _attendenceSource_BL.GetleaveyearByIdAsync(leaveYearId);
                if (result == null) return NotFound(new { success = false, message = "Record not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpGet("GetLeaveYearAllAsync")]
        public async Task<IActionResult> GetLeaveYearAllAsync()
        {
            try
            {
                var result = await _attendenceSource_BL.GetLeaveYearAllAsync();
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }


//encashable
        [AllowAnonymous]
       [HttpGet("GetActiveEncashableLeave")]
        public async Task<IActionResult> GetActiveEncashableLeaveTypesAsync()
        {
            try
            {
                var result = await _attendenceSource_BL.GetActiveEncashableLeaveTypesAsync();
                if (result == null || !result.Any())
                    return NotFound(new { success = false, message = "No active encashable leave types found" });

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("GetActiveEncashableLeaveTypesWithBalance")]
        public async Task<IActionResult> GetActiveEncashableLeaveTypesWithBalance(Guid employeeId)
        {
            try
            {
                var result = await _attendenceSource_BL.GetActiveEncashableLeaveTypesWithBalanceAsync(employeeId);

                if (result == null || result.Count == 0)
                    return NotFound("No leave types or leave balance found for this employee.");

                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while fetching leave types and balances.",
                    Details = ex.Message 
                });
            }
        }

        [AllowAnonymous]
        [HttpGet("GenerateEncashment")]
        public async Task<IActionResult> GenerateEncashment(Guid employeeId, Guid branchId)
        {
            try
            {
                var result = await _attendenceSource_BL.PrepareLeaveEncashment(employeeId, branchId);

                if (result == null)
                    return NotFound("No encashment data found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Error generating leave encashment.",
                    details = ex.Message
                });
            }
        }



        [AllowAnonymous]
        [HttpPost("ApproveLeaveEncashment")]
        public async Task<IActionResult> ApproveEncashment(Guid encashmentId, [FromBody] ApproveEncashmentRequestDto request)
        {
            try
            {
                var result = await _attendenceSource_BL.ApproveLeaveEncashmentAsync(
                    encashmentId,
                    request.ManagerId,
                    request.UtilityFinancialYearId,
                    request.PayHeadId,
                    request.ActionType

                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }








        [AllowAnonymous]
        [HttpGet("GetByManagerId")]
        public async Task<IActionResult> GetByManagerId(Guid managerId)
        {
            try
            {
                var result = await _attendenceSource_BL.GetLeaveEncashmentByManagerIdAsync(managerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [AllowAnonymous]
        [HttpGet("GetLeaveEncashmentDashboard")]
        public async Task<IActionResult> GetLeaveEncashmentDashboard()
        {
            try
            {
                var result = await _attendenceSource_BL.GetAllLeaveEncashmentDashboardAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                return BadRequest(new { message = errorMessage });
            }
        }




        public class ApproveEncashmentRequestDto
        {
            public Guid ManagerId { get; set; }
            public Guid UtilityFinancialYearId { get; set; }
            public Guid PayHeadId { get; set; }
            public string ActionType { get; set; }

        }


        public class HRReviewRequest
        {
            public Guid EmployeeId { get; set; }
            public string Status { get; set; }   
            public string? Remark { get; set; }
        }
    }
}

    


