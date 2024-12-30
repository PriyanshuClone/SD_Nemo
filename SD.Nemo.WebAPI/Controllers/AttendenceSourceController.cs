using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using static SD.Nemo.BAL.Service.AttendenceSource_BL;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendenceSourceController : ControllerBase
    {
        private readonly IAttendenceSource_BL _attendenceSource_BL;

        public AttendenceSourceController(IAttendenceSource_BL attendenceSource_BL)
        {
            _attendenceSource_BL = attendenceSource_BL;

        }


        [HttpPost]
        public async Task<ActionResult> AddAttendence([FromBody] AttendenceSourceDto attendenceDto)
        {
            if (attendenceDto == null)
            {
                return BadRequest("Attendance data is null.");
            }

            var isDuplicate = await _attendenceSource_BL.IsNameDuplicateAsync(attendenceDto.Name);
            if (isDuplicate)
            {
                return Conflict(new { message = " name already exists." });
            }
            
             await _attendenceSource_BL.AddAttendenceAsync(attendenceDto);
           
            return CreatedAtAction(nameof(GetAttendenceById), new { id = attendenceDto.SourceID }, attendenceDto);
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendenceSourceDto>>> GetAttendences()
        {
            var attendences = await _attendenceSource_BL.GetAttendencesAsync();
            if (attendences == null || !attendences.Any())
            {
                throw new KeyNotFoundException("No records found.");
            }

            return Ok(attendences);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttendenceSourceDto>> GetAttendenceById(Guid id)
        {
            var attendence = await _attendenceSource_BL.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return NotFound();
            }

            return Ok(attendence);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendence(Guid id, [FromBody] AttendenceSourceDto attendenceDto)
        {
            if (id != attendenceDto.SourceID)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateAttendenceAsync(id, attendenceDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendence(Guid id)
        {
            await _attendenceSource_BL.DeleteAttendenceAsync(id);
            return NoContent();
        }


        ///////Employee movement Api controller 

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
                    throw  new KeyNotFoundException("No movements found for this employee.");
            }

                return Ok(movements);
            
        }

        ///GEtAllMovement

        [HttpGet("GetAllMovements")]
        
        public async Task<ActionResult<IEnumerable<EmployeeMovementDto>>> GetAllMovementsAsync()
        {
            var movements = await _attendenceSource_BL.GetAllMovementsAsync();
            if (movements == null || !movements.Any())
            {
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(movements);
        }

       




        //GetEmployeeRegisterMovements

        [HttpGet("GetEmployeeRegisterMovements")]
        public async Task<IActionResult> GetEmployeeRegisterMovementsAsync()
        {
            
                List<EmployeeMovemenetRegisterDto> movements = await _attendenceSource_BL.EmployeeMovementRegister();
                if (movements == null || movements.Count == 0)
                {
                    return NotFound("No movements found.");
                }
                return Ok(movements);
            }
            
        

        //EmployeeDaily Summary
        [HttpGet("GetEmployeeMovementSummary")]
        public async Task<ActionResult<List<EmployeeMovemenetRegisterDto>>> GetEmployeeMovementSummary()
        {
           
                var employeeMovements = await _attendenceSource_BL.GetEmployeeMovementSummary();

                if (employeeMovements == null || !employeeMovements.Any())
                {
                    //return NotFound("No employee movement records found.");
                    throw new KeyNotFoundException("No employee movement records found.");
                }

                return Ok(employeeMovements);
            
        }

        //getmanagerbyid
        [HttpGet("GetEmployeeMovementsByManagerId")]
        public async Task<ActionResult<List<EmployeeMovement>>> GetEmployeeMovementsByManagerId(Guid managerId)
        {
            
                var employeeMovements = await _attendenceSource_BL.GetEmployeeMovementsByManagerIdAsync(managerId);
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

        [HttpGet("GetAllHolidayMaster")]
        public async Task<ActionResult<IEnumerable<HolidayMasterDto>>> GetAllHolidaymaster()
        {
            var master = await _attendenceSource_BL.GetAlHolidayMAsterAsync();
            return Ok(master);
        }

        [HttpGet("(GetAllHolidayMasterbyid)")]
        public async Task<ActionResult<HolidayMasterDto>> GetAllHolidayMasterbyid(Guid id)
        {
            var master = await _attendenceSource_BL.GetAllmasterbyid(id);
            if (master == null)
            {
                return NotFound();
            }

            return Ok(master);
        }

        [HttpPut("(UpdateHolidaymaster)")]
        public async Task<IActionResult> UpdateHolidaymaster(Guid id, [FromBody] HolidayMasterDto masterdto)
        {
            if (id != masterdto.HolidayId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateHolidayMasterAsync(id, masterdto);
            return NoContent();
        }

        [HttpDelete("DeleteHoliday")]
        public async Task<IActionResult> DeleteHolidayMaster(Guid id)
        {
            await _attendenceSource_BL.DeleteholidayMaster(id);
            return NoContent();
        }

        //RegularizationtypeMaster
        [HttpPost("AddRegularizationTypeMaster")]
        public async Task<IActionResult> AddRegularizationTypeMaster([FromBody] RegularizationTypeMasterDto requestDto)
        {
            if (requestDto == null)
                return BadRequest("Invalid data.");

            await _attendenceSource_BL.AddRegularizationTypeMaster(requestDto);
            return Ok(requestDto);
            
        }

       
        [HttpGet("GetRegularizationTypeMaster")]
        public async Task<IActionResult> GetRegularizationTypeMaster()
        {
            var regularizationTypes = await _attendenceSource_BL.GetRegularizationTypeMaster();
            return Ok(regularizationTypes);
        }




        //Attendence RegularizationRequest

        //[HttpPost("CreateAttendenceRegularizationRequest")]
        //public async Task<ActionResult> AddRegularizationRequest([FromBody] AttendanceRegularizationRequestsDto requestDto)
        //{
        //    if (requestDto == null)
        //    {
        //        return BadRequest("Attendance data is null.");
        //    }
        //    await _attendenceSource_BL.AddRegularizationRequest(requestDto);
        //    return CreatedAtAction("AddRegularizationRequest", new { id = requestDto.RegularizationRequestId }, requestDto);
        //}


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
        [HttpPost("CreateAttendanceSetup")]
        public async Task<IActionResult> CreateAttendanceSetup([FromBody] AttendanceSetupDto dto)
        {
            try
            {
                await _attendenceSource_BL.AddAttendanceSetupAsync(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("GetAllAttendanceSetups")]

        public async Task<ActionResult<IEnumerable<AttendanceSetupDto>>> GetAllAttendanceSetups()
        {
            var setups = await _attendenceSource_BL.GetAllAttendanceSetupsAsync();
            if (setups == null || !setups.Any())
            {
                //return NotFound("No employee movement records found.");
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(setups);
        }

        //[HttpGet("GetAllAttendanceSetups")]
        //public async Task<IActionResult> GetAllAttendanceSetups()
        //{
        //    try
        //    {
        //        var setups = await _attendenceSource_BL.GetAllAttendanceSetupsAsync();
        //        return Ok(setups);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}


        //LeaveMaster

        [HttpPost("CreateLeaveMaster")]
        public async Task<IActionResult> CreateLeaveMasterAsync([FromBody] Leavemasterdto dto)
        {         
                await _attendenceSource_BL.AddLeaveMasterAsync(dto);
                return Ok(dto);            
        }

        [HttpGet("GetAllLeaveMaster")]
        public async Task<ActionResult<IEnumerable<Leavemasterdto>>> GetAllLeaveMasterAsync()
        {
            var setups = await _attendenceSource_BL.GetAllLeaveMasterAsync();
            if (setups == null || !setups.Any())
            {               
                throw new KeyNotFoundException("No  records found.");
            }
            return Ok(setups);
        }


        [HttpGet("(GetAllLeaveMasterbyid)")]
        public async Task<ActionResult<HolidayMasterDto>> GetAllLeaveMasterbyid(int id)
        {
            var master = await _attendenceSource_BL.GetAllLeaveMasterbyid(id);
            if (master == null)
            {
              throw new KeyNotFoundException("No  records found.");
               
            }

            return Ok(master);
        }


        [HttpPut("(Updateleavemaster)")]
        public async Task<IActionResult> Updateleavemaster(int id, [FromBody] Leavemasterdto masterdto)
        {
            if (id != masterdto.LeavetypeId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateLeaveMasterAsync(id, masterdto);
            return NoContent();
        }

        //leave Setting Master

        //[HttpPost("CreateLeaveSettingMaster")]
        //public async Task<IActionResult> CreateLeaveSettingMasterAsync([FromBody] LeaveSettingmasterDto dto)
        //{
        //    try
        //    {
        //        await _attendenceSource_BL.AddLeaveSettingMasterAsync(dto);
        //        return Ok(dto);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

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


        [HttpGet("(GetAllLeaveSettingMasterbyid)")]
        public async Task<ActionResult<LeaveSettingmasterDto>> GetAllLeaveSettingMasterbyid(int id)
        {
            var master = await _attendenceSource_BL.GetAllLeaveSettingMasterbyid(id);
            if (master == null)
            {
                //return NotFound();
                throw new KeyNotFoundException("No  records found.");
            }

            return Ok(master);
        }



        [HttpPut("(UpdateleaveSettingmaster)")]
        public async Task<IActionResult> Updateleavemaster(int id, [FromBody] LeaveSettingmasterDto masterdto)
        {
            if (id != masterdto.LeaveSettingMasterId)
            {
                return BadRequest();
            }

            await _attendenceSource_BL.UpdateLeaveSettingMasterAsync(id, masterdto);
            return NoContent();
        }


        [HttpDelete("DeleteLeaveSetting")]
        public async Task<IActionResult> DeleteleaveSettingaster(int id)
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


        





    }

}
