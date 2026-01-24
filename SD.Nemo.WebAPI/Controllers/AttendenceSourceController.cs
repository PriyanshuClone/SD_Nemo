using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendenceSourceController : ControllerBase
    {
        private readonly IAttendenceSource_BL _attendenceSource_BL;
        private readonly IEmployeeAttendance_BL _employeeAttendance_BL;

        public AttendenceSourceController(IAttendenceSource_BL attendenceSource_BL, IEmployeeAttendance_BL employeeAttendance_BL)
        {
            _attendenceSource_BL = attendenceSource_BL;
            _employeeAttendance_BL = employeeAttendance_BL;

        }

        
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

        
        [HttpGet("GetAttendences")]
        public async Task<ActionResult<IEnumerable<AttendenceSourceDto>>> GetAttendences()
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

        
        [HttpGet("GetAttendenceById")]
        public async Task<ActionResult<AttendenceSourceDto>> GetAttendenceById(Guid id)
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



       [HttpGet("GetAuditAttendanceSource")]
        public async Task<IActionResult> GetAuditAttendanceSource()
        {
            var data = await _attendenceSource_BL.GetAudit_AttendenceSourcesAsync();
            return Ok(data);
        }


        [HttpGet("GetAuditAttendanceSourcebySourceid")]
        public async Task<IActionResult> GetAuditAttendanceSourcebySourceid(Guid SourceID)
        {
            var data = await _attendenceSource_BL.GetAudit_AttendenceSourceByIdAsync(SourceID);
            return Ok(data);
        }



        [HttpDelete("DeleteAttendence")]
        public async Task<IActionResult> DeleteAttendence(Guid id)
        {
            Log.Verbose("Querying database with SourceID: {Id}", id);
            await _attendenceSource_BL.DeleteAttendenceAsync(id);
            Log.Information("Successfully found record: {@Attendence}", id);
            return NoContent();
        }

        // EmployeeAttendanceSource

        
        [HttpGet("GetEmployeeAttendanceSource")]
        public async Task<IActionResult> GetEmployeeAttendanceSource()
        {
            var data = await _attendenceSource_BL.GetAllEmployeeAttendanceSourcesAsync();
            return Ok(data);
        }


        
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

        
        [HttpPost("UploadBiometricCodes")]
        public async Task<IActionResult> UploadBiometricCodes([FromBody] BulkUploadBiometricCodeRequestDto request)
        {
            Log.Information("Entering UploadBiometricCodes endpoint with {Count} records", request?.BiometricCodes?.Count ?? 0);

            if (request == null || request.BiometricCodes == null || !request.BiometricCodes.Any())
            {
                Log.Warning("UploadBiometricCodes called with null or empty request");
                return BadRequest(new { message = "Request cannot be null or empty" });
            }

            try
            {
                // Get the current user from the claims (you may need to adjust this based on your authentication setup)
                var modifiedBy = User?.Identity?.Name ?? "System";

                var result = await _attendenceSource_BL.UploadBiometricCodesAsync(request, modifiedBy);

                if (result.Success)
                {
                    Log.Information("Successfully uploaded {Count} biometric codes", result.SuccessCount);
                    return Ok(result);
                }
                else
                {
                    Log.Warning("Biometric code upload completed with {SuccessCount} successes and {FailureCount} failures",
                        result.SuccessCount, result.FailureCount);
                    return StatusCode(207, result); // 207 Multi-Status for partial success
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in UploadBiometricCodes endpoint");
                return StatusCode(500, new { message = "An error occurred while uploading biometric codes", error = ex.Message });
            }
        }

        ///////Employee movement Api controller 
        [AllowAnonymous]
        [HttpPost("BulkUploadMovements")]
        public async Task<IActionResult> BulkUploadMovements([FromBody] List<EmployeeMovementBulkUploadDto> request)
        {
            if (request == null || !request.Any())
                return BadRequest("No movement data received.");

            try
            {
                await _attendenceSource_BL.BulkUploadAsync(request);
                return Ok(new { Message = "Bulk upload successful", Status = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message, Status = false });
            }
        }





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

        /// <summary>
        /// API Endpoint: Gets the latest check-in and check-out movement times for an employee on a specific date
        /// This endpoint returns the latest check-in and check-out times recorded for the specified date and employee.
        /// If no check-in or check-out data exists for that date, the respective field will be null.
        /// </summary>
        /// <param name="employeeId">Employee ID to get movements for</param>
        /// <param name="date">Date to get movements for (format: yyyy-MM-dd or yyyy-MM-ddTHH:mm:ss)</param>
        /// <returns>Latest check-in and check-out times for the specified date</returns>
        /// 
        [AllowAnonymous]
        [HttpGet("GetLatestMovementByDate")]
        public async Task<IActionResult> GetLatestMovementByDate(Guid employeeId, [FromQuery] DateTime date)
        {
            try
            {
                if (employeeId == Guid.Empty)
                {
                    return BadRequest("Employee ID is required.");
                }

                if (date == default(DateTime))
                {
                    return BadRequest("Date parameter is required.");
                }

                var result = await _attendenceSource_BL.GetLatestMovementByDateAsync(employeeId, date);

                // Always return the result, even if check-in or check-out is null (as per requirement)
                // The DTO will contain null values for LatestCheckInTime and LatestCheckOutTime if no data exists for that date
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //AttendnacePolicy

        [HttpPost("CreatePolicy")]
         public async Task<IActionResult> CreatePolicy([FromBody] AttendencePolicyDto policy)
        {
            if (policy == null)
                return BadRequest("Policy cannot be null");

            var created = await _attendenceSource_BL.AddPolicyAsync(policy);
            return Ok(created);
        }

        
        [HttpGet("GetPolicies")]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await _attendenceSource_BL.GetPoliciesAsync();
            return Ok(policies);
        }


        [HttpGet("GetPolicyById")]
        public async Task<IActionResult> GetPolicyById(Guid id)
        {
            var policy = await _attendenceSource_BL.GetPolicyByIdAsync(id);
            if (policy == null)
                return NotFound();
            return Ok(policy);
        }


        [HttpPut("UpdatePolicy")]
        public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] AttendencePolicyDto policyDto)
        {
            if (id != policyDto.PolicyId)
                return BadRequest("Mismatched PolicyId.");

            var updated = await _attendenceSource_BL.UpdatePolicyAsync(policyDto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpGet("EvaluateAttendance")]
        public async Task<IActionResult> EvaluateAttendance([FromQuery] Guid shiftIds, [FromQuery] DateTime? date = null, [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        {
            try
            {
                if (shiftIds == null || shiftIds == Guid.Empty)
                    return BadRequest("ShiftId is required");

                List<EmployeeAttendanceDailyDetailResponseDto> data;

                // If both fromDate and toDate are provided, use date range
                if (fromDate.HasValue && toDate.HasValue)
                {
                    if (fromDate.Value > toDate.Value)
                        return BadRequest("From date cannot be greater than to date.");

                    data = await _attendenceSource_BL.EvaluateAttendanceWithLocalTime(shiftIds, fromDate.Value, toDate.Value);
                }
                // If only date is provided, use single date (backward compatibility)
                else if (date.HasValue)
                {
                    data = await _attendenceSource_BL.EvaluateAttendanceWithLocalTime(shiftIds, date.Value);
                }
                else
                {
                    return BadRequest("Either 'date' or both 'fromDate' and 'toDate' parameters are required.");
                }

                if (data == null || !data.Any())
                    return NotFound("No attendance records found for the specified date(s).");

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


        [HttpGet("GetEmployeeRegisterMovements")]
        public async Task<IActionResult> GetEmployeeRegisterMovementsAsync(Guid managerId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var movements = await _attendenceSource_BL.EmployeeMovementRegisterAsync(managerId, startDate, endDate);
                if (movements == null || movements.Count == 0)
                    return NotFound("No records found.");
                return Ok(movements);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        //EmployeeDaily Summary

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

        [HttpPost("BulkCreateHolidayMaster")]
        public async Task<ActionResult> BulkCreateHolidayMaster([FromBody] List<HolidayMasterDto> masterDtos)
        {
            if (masterDtos == null || !masterDtos.Any())
            {
                return BadRequest("Holiday master data is null or empty.");
            }

            try
            {
                var result = await _attendenceSource_BL.BulkCreateHolidayMaster(masterDtos);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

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



        
        [HttpGet("GetRegularizationTypeMasterbyid")]
        public async Task<IActionResult> GetRegularizationTypeMasterbyid(Guid id)
        {
            var regularizationTypes = await _attendenceSource_BL.GetARegularizationTypeMasterid(id);
            return Ok(regularizationTypes);
        }

        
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


        //Attendence Regularization Request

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

        [HttpGet("GetAllRegularizationRequest")]
        public async Task<ActionResult<IEnumerable<AttendanceRegularizationRequestsDto>>> GetAllRegularizationRequest()
        {
            var result = await _attendenceSource_BL.GetAllRegularizationRequest();
            return Ok(result);
        }

        [HttpGet("GetRegularizationRequestByEmployeeId/{employeeId}")]
        public async Task<ActionResult<IEnumerable<AttendanceRegularizationRequestsDto>>> GetRegularizationRequestByEmployeeId(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetRegularizationRequestByEmployeeId(employeeId);
            return Ok(result);
        }

        [HttpGet("GetRegularizationRequestByManagerId/{managerId}")]
        public async Task<ActionResult<IEnumerable<AttendanceRegularizationRequestsDto>>> GetRegularizationRequestByManagerId(Guid managerId)
        {
            var result = await _attendenceSource_BL.GetRegularizationRequestByManagerId(managerId);
            return Ok(result);
        }

        [HttpPost("ApproveRegularizationRequest/{requestId}")]
        public async Task<IActionResult> ApproveRegularizationRequest(Guid requestId, [FromBody] ApproveRequestDto approveDto)
        {
            if (requestId == Guid.Empty)
                return BadRequest(new { message = "Invalid request Id." });

            var result = await _attendenceSource_BL.ApproveRegularizationRequestAsync(requestId, approveDto.ApprovedBy);
            if (!result)
                return NotFound(new { message = "Request not found or already approved." });

            return Ok(new { message = "Request approved successfully.", success = true });
        }

        //LeaveMaster

        [HttpPost("CreateLeaveMaster")]
        public async Task<IActionResult> CreateLeaveMasterAsync([FromBody] Leavemasterdto dto)
        {
            Log.Verbose("Entering CreateLeaveMasterAsync with request: {@RequestDto}", dto);
            await _attendenceSource_BL.AddLeaveMasterAsync(dto);
            Log.Information("Successfully created leave master with details: {@CreatedDto}", dto);
            return Ok(dto);
        }

        [HttpGet("GetAllLeaveMaster")]
        public async Task<ActionResult<IEnumerable<Leavemasterdto>>> GetAllLeaveMasterAsync()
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

        [HttpGet("GetAllLeaveMasterbyid")]
        public async Task<ActionResult<Leavemasterdto>> GetAllLeaveMasterbyid(Guid id)
        {
            var master = await _attendenceSource_BL.GetAllLeaveMasterbyid(id);
            if (master == null)
            {
                throw new KeyNotFoundException("No  records found.");

            }

            return Ok(master);
        }

        
        [HttpPut("Updateleavemaster")]
        public async Task<IActionResult> Updateleavemaster(Guid id, [FromBody] Leavemasterdto masterdto)
        {
            if (id != masterdto.LeaveTypeMasterId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateLeaveMasterAsync(id, masterdto);
            return NoContent();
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


        
        [HttpGet("GetEmployeeLeaveDetails")]
        public async Task<IActionResult> GetEmployeeLeaveDetails(Guid employeeId, Guid? leaveYearId = null)
        {
            if (employeeId == Guid.Empty)
            {
                return BadRequest("Invalid Employee ID.");
            }

            var leaveDetails = await _attendenceSource_BL.GetEmployeeLeaveDetails(employeeId, leaveYearId);

            if (leaveDetails == null || !leaveDetails.Any())
            {
                return NotFound("No leave records found for the given Employee ID.");
            }

            return Ok(leaveDetails);
        }


        [HttpPost("AddLeaveDetails")]
        public async Task<IActionResult> AddLeaveDetails([FromBody] EmployeeleavedetailDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _attendenceSource_BL.AddLeaveDetailAsync(dto);
            return Ok(new { message = "Leave detail added successfully." });
        }

        [HttpPost("AddLeaveDetailsBulk")]
        public async Task<IActionResult> AddLeaveDetailsBulk([FromBody] List<EmployeeleavedetailDto> dtos)
        {
            if (dtos == null || !dtos.Any())
            {
                return BadRequest(new { message = "Leave details list cannot be null or empty." });
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _attendenceSource_BL.AddLeaveDetailsBulkAsync(dtos);
            return Ok(new { message = $"{result.Count} leave detail(s) added successfully.", data = result });
        }



        [HttpGet("GetAllLeavesDetails")]
        public async Task<IActionResult> GetAllLeavesDetails(int pageNumber = 1, int pageSize = 100)
        {
            var result = await _attendenceSource_BL.GetAllLeaveDetails(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("GetAllLeavesDetailsAll")]
        public async Task<IActionResult> GetAllLeavesDetailsAll()
        {
            var result = await _attendenceSource_BL.GetAllLeaveDetails(1, int.MaxValue);
            return Ok(result);
        }


        
        [HttpGet("GetAllLeavesDetailsbyemployeeid")]
        public async Task<IActionResult> GetAllLeavesDetailsbyemployeeid(Guid Employeeid)
        {
            var result = await _attendenceSource_BL.GetAllLeavedetailsbyEmployeeid(Employeeid);
            return Ok(result);
        }

        [HttpGet("GetAllLeavedetailsbyEmployeeLeaveDetailId")]
        public async Task<IActionResult> GetAllLeavesDetailsbyEmployeeLeaveDetailId(Guid EmployeeleaveDetailID)
        {
            var result = await _attendenceSource_BL.GetAllLeavedetailsbyEmployeeLeaveDetailId(EmployeeleaveDetailID);
            return Ok(result);
        }

        [HttpPut("UpdateLeaveDetails")]
        public async Task<IActionResult> UpdateLeaveDetails([FromBody] EmployeeleavedetailDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isUpdated = await _attendenceSource_BL.UpdateLeaveDetailAsync(dto);
            if (!isUpdated)
                return NotFound(new { message = "Leave detail not found." });

            return Ok(new { message = "Leave detail updated successfully." });
        }


        [HttpPut("UpdateleaveApplyRequestStatus")]
        public async Task<IActionResult> UpdateleaveApplyRequestStatus(Guid id, [FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest(new { message = "Status must be provided." });
            }

            bool updated = await _attendenceSource_BL.UpdateLeaveRequestStatusAsync(id, status.Trim());

            if (!updated)
            {
                return NotFound(new { message = "Leave request not found or update failed." });
            }

            return Ok(new { message = "Leave request status updated successfully." });
        }

        ///manager/


        [HttpGet("GetleaveApplyRequestsByManager")]
        public async Task<IActionResult> GetleaveApplyRequestsByManager(Guid managerId)
        {
            var result = await _attendenceSource_BL.GetleaveRequestsByManagerIdAsync(managerId);
            return Ok(result);
        }




        

        [HttpGet("GetAllleaveAction")]
        public async Task<IActionResult> GetAllLeaveAction()
        {
            var result = await _attendenceSource_BL.GetAllLeaveAction();
            return Ok(result);
        }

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


        
        [HttpGet("GetAttendanceSummaary")]
        public async Task<IActionResult> GetAttendanceSummaary(Guid employeeId, string month, string year)
        {
            var data = await _attendenceSource_BL.GetEmployeeAttendanceAsync(employeeId, month, year);
            return Ok(data);
        }

        
        [HttpGet("GetTeamAttendanceSummary")]
        public async Task<IActionResult> GetTeamAttendanceSummary([FromQuery] Guid managerId, [FromQuery] string month, [FromQuery] string year)
        {

            var result = await _attendenceSource_BL.GetTeamAttendanceSummaryAsync(managerId, month, year);
            return Ok(result);

        }


        [HttpPost("SaveEmployeeMonthlyAttendance")]
        public async Task<IActionResult> SaveEmployeeMonthlyAttendance(Guid employeeId, string month, string year, Guid? BranchOTSettingID = null)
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


        



        
        [HttpGet("GetEmployeeMonthlyAttendanceList")]
        public async Task<IActionResult> GetEmployeeMonthlyAttendanceList(Guid employeeId, string month, string year)
        {
            try
            {
                // Get employee-specific attendance data
                var employeeAttendanceList = await _attendenceSource_BL.GetEmployeeAttendanceListAsync(employeeId, month, year);
                
                // Get monthly attendance data for all employees
                var monthlyAttendanceData = await _employeeAttendance_BL.GetMonthlyEmployeeAttendanceAsync();
                
                // Filter monthly data to only include the requested month-year (case-insensitive matching)
                var monthYearKey = $"{month}-{year}";
                var filteredMonthlyData = new Dictionary<string, List<EmployeeAttendanceFieldDto>>();
                
                // Find matching key (case-insensitive)
                var matchingKey = monthlyAttendanceData.Keys.FirstOrDefault(k => 
                    string.Equals(k, monthYearKey, StringComparison.OrdinalIgnoreCase));
                
                if (matchingKey != null)
                {
                    filteredMonthlyData[matchingKey] = monthlyAttendanceData[matchingKey];
                }
                
                // Combine both data sources
                var combinedResult = new EmployeeMonthlyAttendanceCombinedResponseDto
                {
                    EmployeeAttendanceList = employeeAttendanceList,
                    MonthlyAttendanceData = filteredMonthlyData
                };
                
                return Ok(combinedResult);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        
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

        /// <summary>
        /// Gets distinct month and year combinations from EmployeeAttendances table
        /// Returns a list of all unique month/year combinations that have attendance data
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        [HttpGet("GetEmployeeAttendanceDistinctMonthYear")]
        public async Task<IActionResult> GetEmployeeAttendanceDistinctMonthYear()
        {
            try
            {
                var result = await _attendenceSource_BL.GetEmployeeAttendanceDistinctMonthYearAsync();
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
                return Ok(new { message = "Leave count updated successfully.", success = true });
            else
                return NotFound(new { message = "Leave details not found for this employee." });
        }

        //-----------------------------------------end attendence-----------------

        
        [HttpPost("RegisterByHr")]
        public async Task<IActionResult> RegisterByHr([FromBody] HrRegisterEmployeeDto model)
        {
            var result = await _attendenceSource_BL.RegisterByHr(model);
            return Ok(new { message = "Employee registered successfully by HR", data = result });
        }


        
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





        
        [HttpPost("CreateBasicDetail")]
        public async Task<IActionResult> CreateBasicDetail([FromBody] EmployeeBasicdetaildto basicDetail)
        {
            if (basicDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveBasicDetailAsync(basicDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }

        
        [HttpGet("GetEmployeebasicDetailsById")]
        public async Task<IActionResult> GetEmployeebasicDetailsById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeBasicDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        
        [HttpPut("UpdateBasicDetails")]
        public async Task<IActionResult> UpdateBasicDetail(Guid employeeId, [FromBody] EmployeeBasicdetaildto basicDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateBasicDetailTempByEmployeeIdAsync(employeeId, basicDetailDto, modifiedBy);

            return Ok(new { message = "Basic detail update in temp", result });
        }



        
        [HttpPut("UpdatePersonalDetails")]
        public async Task<IActionResult> UpdatePersonalDetails(Guid employeeId, [FromBody] EmployeePersonalDetailsDto personalDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatepersonalDetailTempByEmployeeIdAsync(employeeId, personalDetailDto, modifiedBy);

            return Ok(new { message = "personal detail update in temp", result });
        }


        
        [HttpPut("UpdatecontactDetails")]
        public async Task<IActionResult> UpdatecontactDetails(Guid employeeId, [FromBody] EmployeeContactDetailsDto contactDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatecontactDetailTempByEmployeeIdAsync(employeeId, contactDetailDto, modifiedBy);

            return Ok(new { message = "contact detail update in temp", result });
        }



        
        [HttpPut("UpdateAddressDetails")]
        public async Task<IActionResult> UpdateAddressDetails(Guid employeeId, [FromBody] AddressDetailRequestsDto addressDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateAddressDetailTempByEmployeeIdAsync(employeeId, addressDetailDto, modifiedBy);

            return Ok(new { message = "contact detail update in temp", result });
        }


        
        [HttpPut("UpdatefamilyDetails")]
        public async Task<IActionResult> UpdatefamilyDetails(Guid employeeId, [FromBody] List<EmployeeFamilyDetailsDto> familyDetailDto)
        {
            if (familyDetailDto == null || !familyDetailDto.Any())
                return BadRequest(new { message = "Family details list cannot be null or empty." });

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateFamilyDetailTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



       
        [HttpPut("UpdatefamilycontactDetails")]
        public async Task<IActionResult> UpdatefamilycontactDetails(Guid employeeId, [FromBody] List<EmployeeContactDetaalFamilyDto> contactfamilydto)
        {

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateFamilycontactDetailTempByEmployeeIdAsync(employeeId, contactfamilydto, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



        
        [HttpPut("UpdateidentificationDetails")]
        public async Task<IActionResult> UpdateIdentificationDetails(Guid employeeId, [FromBody] List<EmployeeIdentificationProofsDto> IdentificationProofs)
        {

            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(employeeId, IdentificationProofs, modifiedBy);

            return Ok(new { message = "Family details updated in temp", result });
        }



        //bankdetail--
        
        [HttpPost("CreateBankDetail")]
        public async Task<IActionResult> CreateBankDetail([FromBody] EmployeeBankDetaelDto bankDetail)
        {
            if (bankDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveBankDetailAsync(bankDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }



        
        [HttpPut("UpdateBankDetail")]
        public async Task<IActionResult> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateBankDetailTempByEmployeeIdAsync(employeeId, bankDetailDto, modifiedBy);

            return Ok(new { message = "Basic detail update in temp", result });
        }


        
        [HttpGet("GetEmployeebankDetailsByIdAsync")]
        public async Task<IActionResult> GetEmployeebankDetailsByIdAsync(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeebankDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }




        //employeepersonaldetail--
        
        [HttpPost("CreateEmployeeDetails")]
        public async Task<IActionResult> CreateEmployeeDetails([FromBody] EmployeeCombinedDetailDto bankDetail)
        {
            if (bankDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeDetailsTempAsync(bankDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }




        
        [HttpGet("GetEmployeeTempDetails")]
        public async Task<IActionResult> GetEmployeeTempDetails(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeTempDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //employeeeducation
        
        [HttpPost("Createeducationdetail")]
        public async Task<IActionResult> Createeducationdetail([FromBody] EmployeeEducationDetailsDto educationDetail)
        {
            if (educationDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveeducationDetailTempAsync(educationDetail, submittedBy);

            return Ok(new { message = "EducationDetail saved in temp", batchId });
        }



         
        [HttpPut("UpdateEducationDetail")]
        public async Task<IActionResult> UpdateEducationDetailTempAsync(  Guid employeeId, [FromBody] EmployeeEducationDetailsDto educationDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEducationDetailTempByEmployeeIdAsync(employeeId,educationDetailDto, modifiedBy);

            return Ok(new { message = "EducationDetail update in temp", result });
        }



        
        [HttpGet("GetEmployeeeducationDetails")]
        public async Task<IActionResult> GetEmployeeeducationDetails(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeeducationDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //EmployeeStuatorydetail--
        
        [HttpPost("Createstuatorydetail")]
        public async Task<IActionResult> Createstuatorydetail([FromBody] EmployeeStatutoriesIdentityNoDto statutoryDetail)
        {
            if (statutoryDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveStatutoriesTempAsync(statutoryDetail, submittedBy);

            return Ok(new { message = "Statutories detail saved in temp", batchId });
        }

   

        
        [HttpPut("UpdateStuatoryDetail")]
        public async Task<IActionResult> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeStatutoriesIdentityNoDto statutoriesDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateStatutoriesTempByEmployeeIdAsync(employeeId, statutoriesDetailDto, modifiedBy);

            return Ok(new { message = "Statutories detail update in temp", result });
        }

        
        [HttpGet("GetEmployeeStatutoriesById")]
        public async Task<IActionResult> GetEmployeeStatutoriesById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeStatutoriesByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        //familydetail---
        
        [HttpPost("Createfamilydetail")]
        public async Task<IActionResult> Createfamilydetail([FromBody] EmployeeFamilyDetailsDto familyDetail)
        {
            if (familyDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveemployeefamilydetailsTempAsync(familyDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }


        
        [HttpPut("UpdatefamilyDetail")]
        public async Task<IActionResult> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeFamilyDetailsDto familyDetailDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatefamilyTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);

            return Ok(new { message = "Statutories detail update in temp", result });
        }


        
        [HttpGet("GetEmployeeFamilyDetailsById")]
        public async Task<IActionResult> GetEmployeeFamilyDetailsById(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeFamilyDetailsByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }



        
        [HttpGet("GetEmployeeNomineesByIdAsync")]
        public async Task<IActionResult> GetEmployeeNomineesByIdAsync(Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeNomineesByIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No records found" });

            return Ok(result);
        }


        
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
        
        [HttpPost("PfPreviousEmployeeDetails")]
        public async Task<IActionResult> CreatePfPreviousEmployeeDetails([FromBody] PfPreviousEmployeeDetailsDto previousDto)
        {
            if (previousDto == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var employeeid = await _attendenceSource_BL.SavePfPreviousEmployeeDetailsTempAsync(previousDto, submittedBy);

            return Ok(new { message = "PfPreviousEmployeeDetails saved in temp", employeeid });
        }


        
        [HttpPut("UpdatepfpreviousDetail")]
        public async Task<IActionResult> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, [FromBody] PfPreviousEmployeeDetailsDto previousDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdatepfpreviousTempByEmployeeIdAsync(employeeId, previousDto, modifiedBy);

            return Ok(new { message = "pfprevious detail update in temp", result });
        }



        
        [HttpGet("Getprevioudemployeedetail")]
        public async Task<IActionResult> Getprevioudemployeedetail(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetPfPreviousEmployeeDetailsByIdAsync(employeeId);
            return Ok(pendingBatches);
        }



        //medical
        
        [HttpPost("Createmedicaldetail")]
        public async Task<IActionResult> Createmedicaldetail([FromBody] EmployeeMedicalDetailDto medicalDetail)
        {
            if (medicalDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeMedicalDetailsTempAsync(medicalDetail, submittedBy);

            return Ok(new { message = "medical detail saved in temp", batchId });
        }



        
        [HttpPut("UpdateMedicalDetail")]
        public async Task<IActionResult> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, [FromBody] EmployeeMedicalDetailDto medicaldto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeMedicalDetailsByEmployeeIdAsync(employeeId, medicaldto, modifiedBy);

            return Ok(new { message = "medical detail update in temp", result });
        }


        
        [HttpGet("GetEmployeeMedicalDetailsById")]
        public async Task<IActionResult> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetEmployeeMedicalDetailsByIdAsync(employeeId);
            return Ok(pendingBatches);
        }



        
        [HttpPost("CreateEmployeeDecelaration")]
        public async Task<IActionResult> CreateEmployeeDecelaration([FromBody] DeclarationAndAgreementDto aggrementDetail)
        {
            if (aggrementDetail == null)
                return BadRequest("Invalid data");

            string submittedBy = "employee@example.com";

            var batchId = await _attendenceSource_BL.SaveEmployeeDecelarationTempAsync(aggrementDetail, submittedBy);

            return Ok(new { message = "Basic detail saved in temp", batchId });
        }



        
        [HttpPut("UpdateDecelarationDetail")]
        public async Task<IActionResult> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, [FromBody] DeclarationAndAgreementDto declarationDto)
        {
            string modifiedBy = "employee@example.com";

            var result = await _attendenceSource_BL.UpdateEmployeeDecelarationByEmployeeIdAsync(employeeId, declarationDto, modifiedBy);

            return Ok(new { message = "Decelaration detail update in temp", result });
        }



        
        [HttpGet("GetDeclarationAndAgreementById")]
        public async Task<IActionResult> GetDeclarationAndAgreementByIdAsync(Guid employeeId)
        {
            var pendingBatches = await _attendenceSource_BL.GetDeclarationAndAgreementByIdAsync(employeeId);
            return Ok(pendingBatches);
        }


        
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





        
        /*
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
        */


        
        /*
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
        */


        
        /*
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
        */


//
        
        [HttpGet("GetDashboardSummaryDistinct")]
        public async Task<IActionResult> GetDashboardSummaryDistinct()
        {
            var result = await _attendenceSource_BL.GetDashboardSummaryDistinctAsync();
            return Ok(result);
        }


        
        [HttpGet("GetDashboardEmployeeOnboard")]
        public async Task<IActionResult> GetDashboardEmployeeOnboard()
        {
            var result = await _attendenceSource_BL.GetDashboardSummaryFromOnBoardStatusesAsync();
            return Ok(result);
        }

        
        [HttpGet("GetHRDashboard")]
        public async Task<IActionResult> GetHRDashboard()
        {
            var result = await _attendenceSource_BL.GetHRDashboardSummaryFromOnBoardStatusesAsync();
            return Ok(result);
        }




        
        [HttpGet("GetEmployeesByStatusAsync")]
        public async Task<IActionResult> GetEmployeesByStatusAsync(string status)
        {
            var result = await _attendenceSource_BL.GetEmployeesByStatusAsync(status);
            return Ok(result);
        }


        
        [HttpGet("GetEmployeeRecordsbyid")]
        public async Task<IActionResult> GetEmployeeRecordsAsync(string status, Guid employeeId)
        {
            var result = await _attendenceSource_BL.GetEmployeeRecordsAsync(status, employeeId);
            return Ok(result);
        }

        /// <summary>
        /// Gets distinct month and year combinations from employeeAttendanceDailyDetails table for a specific employee
        /// </summary>
        /// <param name="employeeId">Employee ID to filter by</param>
        /// <returns>List of distinct month and year combinations</returns>
        [HttpGet("GetEmployeeDailyAttendanceDistinctMonthYear")]
        public async Task<IActionResult> GetEmployeeDailyAttendanceDistinctMonthYear(Guid employeeId)
        {
            try
            {
                if (employeeId == Guid.Empty)
                    return BadRequest("Employee ID is required.");

                var result = await _attendenceSource_BL.GetEmployeeDailyAttendanceDistinctMonthYearAsync(employeeId);
                
                if (result == null || !result.Any())
                    return NotFound("No attendance records found for this employee.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving distinct month/year for employee {EmployeeId}", employeeId);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        
        [HttpPost("RegisterByHrBulkmail")]
        public async Task<IActionResult> RegisterByHrBulkmail([FromBody] List<HrRegisterEmployeeDto> models)
        {
            var result = await _attendenceSource_BL.RegisterByHrBulkAsync(models);
            return Ok(new { message = "Employees registered successfully.", data = result });
        }


        
        [HttpPost("update-onboarding-status")]
        public async Task<IActionResult> UpdateOnboardingStatus(string email)
        {
            await _attendenceSource_BL.UpdateOnboardingFromBatchAsync(email);
            return Ok(new { message = "Onboarding status updated successfully.", success = true });
        }




        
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



        
        [HttpGet("GetEmployeeFormStatusesbyemployeeId")]
        public async Task<IActionResult> GetEmployeeFormStatuses(Guid employeeId)
        {
            var statuses = await _attendenceSource_BL.GetEmployeeFormStatusesAsync(employeeId);
            return Ok(statuses);
        }

        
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

        
        [HttpGet("GetHRReview")]
        public async Task<IActionResult> GetHRReview(Guid employeeId)
        {
            var review = await _attendenceSource_BL.GetHRReviewAsync(employeeId);

            if (review == null)
                return NotFound("No HR review found for this employee");

            return Ok(review);
        }


        
        [HttpGet("GetHRReviewstatus")]
        public async Task<IActionResult> GetHRReviewstatus(string status)
        {
            var result = await _attendenceSource_BL.GetHRReview(status);
            return Ok(result);
        }




        
        [HttpGet("GetEmployeeOnBoardList")]
        public async Task<IActionResult> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null)
        {
            var result = await _attendenceSource_BL.GetEmployeeOnBoardListAsync(byEmployeeId);
            return Ok(result);
        }



        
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


        //This API retrieves all movement records for a specific employee within a given date range

        //Atul 03-12-2025
       [AllowAnonymous]
        [HttpGet("GetEmployeeRegisterMovementsByEmployeeId")]
        public async Task<IActionResult> GetEmployeeRegisterMovementsByEmployeeIdAsync(Guid employeeId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var movements = await _attendenceSource_BL.EmployeeMovementRegisterByEmployeeIdAsync(employeeId, startDate, endDate);

                return Ok(movements);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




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


        [HttpPost("ArchiveEmployeemovement")]
        public async Task<IActionResult> ArchiveEmployeemovement()
        {
            try
            {
                await _attendenceSource_BL.ArchiveOldMovementAsync();
                return Ok(new { message = "Archival completed successfully.", success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error: {ex.Message}" });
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

    


