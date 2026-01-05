using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;
using static SD.Nemo.BAL.DtoModels.HolidayMasterDto;

namespace SD.Nemo.BAL.Service
{
    public class AttendenceSource_BL : IAttendenceSource_BL
    {

        private readonly IAttendenceSource_DL _attendence;
        private readonly IMapper _mapper;
        private readonly IOtpService_BL _otpService;
        private readonly IEmployeeService_DL _employeeService_DL;
        private readonly IBranchProbationSetting_DL _branchProbationSetting_DL;

        private static readonly TimeZoneInfo IndianZone =
       TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public AttendenceSource_BL(IAttendenceSource_DL attendence, IMapper mapper, IOtpService_BL otpService , IEmployeeService_DL employeeService_DL, IBranchProbationSetting_DL branchProbationSetting_DL)
        {
            _attendence = attendence;
            _mapper = mapper;
            _otpService = otpService;
            _employeeService_DL = employeeService_DL;
            _branchProbationSetting_DL = branchProbationSetting_DL;
        }


        public async Task AddAttendenceAsync(AttendenceSourceDto attendenceDto)
        {
            Log.Information("Entering AddAttendenceAsync in Business Layer with data: {@AttendenceDto}", attendenceDto);
            var isDuplicate = await IsNameDuplicateAsync(attendenceDto.Name);
            if (isDuplicate)
            {
                throw new InvalidOperationException("name already exists.");
            }
            var attendence = _mapper.Map<AttendenceSource>(attendenceDto);
            Log.Information("Entering AddAttendenceAsync in Database Layer with data: {@AttendenceDto}", attendence);
            await _attendence.AddAttendenceAsync(attendence);
            Log.Information("Successfully added attendance entry to database: {@AttendenceEntity}", attendence);
            Log.Information("Exiting AddAttendenceAsync in Business Layer with processed data: {@AttendenceDto}", attendenceDto);
        }


        //unique name code

        public async Task<bool> IsNameDuplicateAsync(string name)
        {
            var existingAttendence = await _attendence.GetByNameAsync(name);
            return existingAttendence != null;
        }

        public async Task DeleteAttendenceAsync(Guid id)
        {
            await _attendence.DeleteAttendenceAsync(id);
        }

        public async Task<AttendenceSourceDto> GetAttendenceByIdAsync(Guid id)
        {
            var attendence = await _attendence.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<AttendenceSourceDto>(attendence);
        }


        public async Task<IEnumerable<AttendenceSourceDto>> GetAttendencesAsync()
        {
            Log.Information("Entering GetAttendencesAsync method in Business Layer");
            Log.Information("Attempting to fetch GetAttendencesAsync data from the databaselayer...");
            var attendences = await _attendence.GetAttendencesAsync();
            var attendenceDtos = _mapper.Map<IEnumerable<AttendenceSourceDto>>(attendences);
            Log.Information("Successfully fetched {AttendanceCount} attendances from databaselayer", attendences.Count());
            Log.Information("Exiting GetAttendencesAsync in Business Layer with processed data: {@AttendenceDtos}", attendenceDtos);

            return attendenceDtos;
        }

        public async Task UpdateAttendenceAsync(Guid id, AttendenceSourceDto attendenceDto)
        {
            var attendence = await _attendence.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return;
            }
            _mapper.Map(attendenceDto, attendence);

            await _attendence.UpdateAttendenceAsync(attendence);
        }




        public async  Task<List<Audit_AttendenceSource>> GetAudit_AttendenceSourcesAsync()
        {
            var data = await _attendence.GetAudit_AttendenceSourcesAsync();
                return data;
        }


      public async  Task<Audit_AttendenceSource?> GetAudit_AttendenceSourceByIdAsync(Guid SourceID)
       {
            var data = await _attendence.GetAudit_AttendenceSourceByIdAsync(SourceID);
            return data;
        }

        //EmployeeAttendanceSource
        public async Task<List<EmployeeAttendanceSourceDto>> GetAllEmployeeAttendanceSourcesAsync()
        {
            var result = await _attendence.GetAllEmployeeAttendanceSourcesAsync();
            return _mapper.Map<List<EmployeeAttendanceSourceDto>>(result);
        }

        public async Task<List<EmployeeAttendanceSourceDto>> GetEmployeeAttendanceSourcesByEmployeeIdAsync(Guid employeeId)
        {
            var result = await _attendence.GetEmployeeAttendanceSourcesByEmployeeIdAsync(employeeId);
            return _mapper.Map<List<EmployeeAttendanceSourceDto>>(result);
        }

        public async Task<BulkUploadBiometricCodeResponseDto> UploadBiometricCodesAsync(BulkUploadBiometricCodeRequestDto request, string modifiedBy)
        {
            Log.Information("Entering UploadBiometricCodesAsync with {Count} records", request?.BiometricCodes?.Count ?? 0);

            var response = new BulkUploadBiometricCodeResponseDto
            {
                TotalRecords = request?.BiometricCodes?.Count ?? 0,
                SuccessCount = 0,
                FailureCount = 0,
                Results = new List<BiometricCodeUploadResult>()
            };

            if (request == null || request.BiometricCodes == null || !request.BiometricCodes.Any())
            {
                response.Success = false;
                response.Message = "No biometric codes provided";
                return response;
            }

            foreach (var biometricCodeDto in request.BiometricCodes)
            {
                var result = new BiometricCodeUploadResult
                {
                    EmployeeId = biometricCodeDto.EmployeeId,
                    SourceID = biometricCodeDto.SourceID
                };

                try
                {
                    // Validate required fields
                    if (biometricCodeDto.EmployeeId == Guid.Empty || biometricCodeDto.SourceID == Guid.Empty)
                    {
                        result.Success = false;
                        result.Message = "EmployeeId and SourceID are required";
                        response.FailureCount++;
                        response.Results.Add(result);
                        continue;
                    }

                    // Check if employee exists
                    var employee = await _attendence.GetEmployeeByIdAsync(biometricCodeDto.EmployeeId);
                    if (employee == null)
                    {
                        result.Success = false;
                        result.Message = "Employee not found";
                        response.FailureCount++;
                        response.Results.Add(result);
                        continue;
                    }

                    // Check if source exists
                    var source = await _attendence.GetAttendenceByIdAsync(biometricCodeDto.SourceID);
                    if (source == null)
                    {
                        result.Success = false;
                        result.Message = "Attendance source not found";
                        response.FailureCount++;
                        response.Results.Add(result);
                        continue;
                    }

                    // Create or update EmployeeAttendanceSource
                    var employeeAttendanceSource = new EmployeeAttendanceSource
                    {
                        EmployeeId = biometricCodeDto.EmployeeId,
                        SourceID = biometricCodeDto.SourceID,
                        BiometricCode = biometricCodeDto.BiometricCode,
                        ModifiedBy = modifiedBy ?? "System"
                    };

                    var savedRecord = await _attendence.CreateOrUpdateEmployeeAttendanceSourceAsync(employeeAttendanceSource);

                    result.Success = true;
                    result.Message = "Biometric code saved successfully";
                    response.SuccessCount++;
                    response.Results.Add(result);

                    Log.Information("Successfully saved biometric code for EmployeeId: {EmployeeId}, SourceID: {SourceID}, BiometricCode: {BiometricCode}",
                        biometricCodeDto.EmployeeId, biometricCodeDto.SourceID, biometricCodeDto.BiometricCode);
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Message = $"Error: {ex.Message}";
                    response.FailureCount++;
                    response.Results.Add(result);

                    Log.Error(ex, "Error saving biometric code for EmployeeId: {EmployeeId}, SourceID: {SourceID}",
                        biometricCodeDto.EmployeeId, biometricCodeDto.SourceID);
                }
            }

            response.Success = response.FailureCount == 0;
            response.Message = response.Success
                ? $"Successfully uploaded {response.SuccessCount} biometric code(s)"
                : $"Uploaded {response.SuccessCount} record(s) successfully, {response.FailureCount} record(s) failed";

            Log.Information("Exiting UploadBiometricCodesAsync. Success: {SuccessCount}, Failure: {FailureCount}",
                response.SuccessCount, response.FailureCount);

            return response;
        }



        public async Task<bool> BulkUploadAsync(List<EmployeeMovementBulkUploadDto> movementDtos)
        {
            if (movementDtos == null || movementDtos.Count == 0)
                throw new ArgumentException("Movement list cannot be empty.");

            foreach (var dto in movementDtos)
            {
                // 1️⃣ Validate movement type
                if (!IsValidMovementType(dto.MovementType))
                    throw new Exception($"Invalid MovementType '{dto.MovementType}'. Allowed values: IN / OUT");

                // 2️⃣ Get mapping record using EmployeeId + SourceId
                var attendanceSource =
                    await _attendence.GetAttendanceSourceAsync(dto.EmployeeId, dto.SourceID);

                if (attendanceSource == null)
                    throw new Exception(
                        $"EmployeeAttendanceSource not found for EmployeeId: {dto.EmployeeId} and SourceID: {dto.SourceID}");

                // 3️⃣ Get Company timezone for this employee
                var employee = await _attendence.GetEmployeeByIdAsync(dto.EmployeeId);
                if (employee == null)
                    throw new Exception($"Employee not found for EmployeeId: {dto.EmployeeId}");

                // Get Company to retrieve timezone - query directly from context via employee
                var company = employee.Company;
                var companyTimezone = company != null && !string.IsNullOrWhiteSpace(company.Timezone)
                    ? GetCompanyTimezone(company.Timezone)
                    : IndianZone; // Fallback to IST

                // 4️⃣ Convert local time (in company timezone) to UTC Unix timestamp
                // The incoming MovementTime is in company timezone, convert to UTC for storage
                long unixTime = ConvertToUnixTimestamp(dto.MovementTime, companyTimezone);

                // 4️⃣ Prepare entity
                var movementEntity = new EmployeeMovement
                {
                    MovementID = dto.MovementID == Guid.Empty ? Guid.NewGuid() : dto.MovementID,
                    MovementType = dto.MovementType,
                    MovementTimeUnix = unixTime, // Store directly as Unix timestamp
                    EmployeeAttendanceSouceId = attendanceSource.EmployeeAttendanceSouceId,
                    CreatedBy = "System",
                    ModifiedBy = "System",
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                  
                };

                // 5️⃣ Insert
                await _attendence.InsertMovementAsync(movementEntity);
            }

            // 6️⃣ Final save
            await _attendence.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Gets timezone from Company, with fallback to IST if not found or invalid
        /// </summary>
        private TimeZoneInfo GetCompanyTimezone(string timezoneName)
        {
            if (string.IsNullOrWhiteSpace(timezoneName))
                return IndianZone; // Fallback to IST

            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timezoneName);
            }
            catch
            {
                // If timezone is invalid, fallback to IST
                return IndianZone;
            }
        }

        /// <summary>
        /// Converts a DateTime in company timezone to Unix timestamp (UTC)
        /// The incoming DateTime is treated as company timezone and converted to UTC for storage
        /// </summary>
        private long ConvertToUnixTimestamp(DateTime localTime, TimeZoneInfo timezone)
        {
            // Treat incoming time as local timezone (Unspecified kind)
            DateTime localDateTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
            
            // Convert local timezone to UTC
            DateTime utcDateTime = TimeZoneInfo.ConvertTimeToUtc(localDateTime, timezone);
            
            // Convert to Unix timestamp
            return new DateTimeOffset(utcDateTime).ToUnixTimeSeconds();
        }

        /// <summary>
        /// Converts UTC DateTime to company timezone for display in API responses
        /// </summary>
        private DateTime ConvertUtcToTimezone(DateTime utcTime, TimeZoneInfo timezone)
        {
            // Ensure the time is treated as UTC
            DateTime utcDateTime = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
            
            // Convert UTC to company timezone
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timezone);
        }

        private bool IsValidMovementType(string type)
        {
            if (string.IsNullOrWhiteSpace(type)) return false;

            type = type;
            return type == "In" || type == "Out";
        }







        public async Task CreateMovementAsync(EmployeeMovementDto movementDto)
        {
            try
            {
                // Convert the incoming MovementTime to UTC before storing
                // The incoming time might be in IST or UTC, so we need to handle both cases
                DateTime utcMovementTime;
                
                if (movementDto.MovementTime.Kind == DateTimeKind.Utc)
                {
                    // Already UTC, use as-is
                    utcMovementTime = movementDto.MovementTime;
                }
                else if (movementDto.MovementTime.Kind == DateTimeKind.Local)
                {
                    // Convert from local time to UTC
                    utcMovementTime = movementDto.MovementTime.ToUniversalTime();
                }
                else
                {
                    // DateTimeKind.Unspecified - assume it's in IST and convert to UTC
                    TimeZoneInfo indianZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    // Create a DateTimeOffset from IST timezone and convert to UTC
                    DateTimeOffset istOffset = new DateTimeOffset(movementDto.MovementTime, indianZone.GetUtcOffset(movementDto.MovementTime));
                    utcMovementTime = istOffset.UtcDateTime;
                }
                
                // Set the UTC time in the DTO
                movementDto.MovementTime = DateTime.SpecifyKind(utcMovementTime, DateTimeKind.Utc);
                
                var movement = _mapper.Map<EmployeeMovement>(movementDto);
                await _attendence.CreateMovementAsync(movement);

                Console.WriteLine($"Movement created successfully at: {movement.MovementTime}");

                if (movementDto.MovementType.Equals("Out", StringComparison.OrdinalIgnoreCase))
                {
                    bool isOvertimeAllowed = await _attendence.IsOvertimeAllowedAsync(movementDto.EmployeeAttendanceSouceId);

                    if (isOvertimeAllowed)
                    {
                        await _attendence.UpsertOvertimeAfterCheckoutAsync(
                            movementDto.EmployeeAttendanceSouceId,
                            movementDto.ShiftID,
                            movementDto.branchOtSettingId,
                            movementDto.MovementTime
                        );
                    }
                    else
                    {
                        Console.WriteLine("Overtime not allowed for this employee. Skipping overtime calculation.");
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeMovementDto>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            var movements = await _attendence.GetMovementsByEmployeeIdAsync(employeeId);
            return _mapper.Map<List<EmployeeMovementDto>>(movements);
        }

        public async Task<List<EmployeeMovementDto>> GetAllMovementsAsync(Guid? companyBranchId = null)
        {
            var movements = await _attendence.GetAllMovementsAsync(companyBranchId);
            return _mapper.Map<List<EmployeeMovementDto>>(movements);
        }

        /// <summary>
        /// Business Logic: Gets the latest check-in and check-out movement times for an employee on a specific date
        /// This method calls the data layer to retrieve the latest check-in and check-out movements for the specified date
        /// and maps them to a DTO containing the movement times. Returns null for check-in or check-out if no data found for that date.
        /// </summary>
        /// <param name="employeeId">Employee ID to get movements for</param>
        /// <param name="date">Date to get movements for (only date part is used)</param>
        /// <returns>DTO containing the latest check-in and check-out times for the specified date</returns>
        /// 

        public async Task<TodayMovementDto> GetLatestMovementByDateAsync(Guid employeeId, DateTime date)
        {
            // Get the latest check-in and check-out movements from data layer for the specified date
            var latestCheckIn = await _attendence.GetLatestCheckInByDateAsync(employeeId, date);
            var latestCheckOut = await _attendence.GetLatestCheckOutByDateAsync(employeeId, date);

            // Map to DTO - will be null if no movement found for that date
            var result = new TodayMovementDto
            {
                EmployeeId = employeeId,
                LatestCheckInTime = latestCheckIn?.MovementTime,
                LatestCheckOutTime = latestCheckOut?.MovementTime,
                CheckInMovementId = latestCheckIn?.MovementID,
                CheckOutMovementId = latestCheckOut?.MovementID
            };

            return result;
        }


        public async Task<List<Employeeselfmomentdto>> GetAllMovementsAsyncc()
        {
            var movements = await _attendence.GetAllMovementsAsyncc();
            return _mapper.Map<List<Employeeselfmomentdto>>(movements);
        }


        ////Employee movement Register----------------------------------

        public async Task<List<EmployeeMovemenetRegisterDto>> EmployeeMovementRegisterAsync(Guid managerId, DateTime startDate, DateTime endDate)
        {
            var employeeIds = await _attendence.GetManagedEmployeeIdsAsync(managerId);
            if (employeeIds == null || employeeIds.Count == 0)
                throw new Exception("No employees found under manager.");

            var movementData = await _attendence.EmployeeMovementsByDateRangeAsync(employeeIds, startDate, endDate);

            var groupedMovements = movementData
                .GroupBy(m => m.EmployeeAttendanceSource.EmployeeId)
                .Select(g =>
                {
                    var firstMovement = g.First();
                    var company = firstMovement.EmployeeAttendanceSource?.EmployeeBasicDetail?.Company;
                    var companyTimezone = company != null && !string.IsNullOrWhiteSpace(company.Timezone)
                        ? GetCompanyTimezone(company.Timezone)
                        : IndianZone; // Fallback to IST

                    return new EmployeeMovemenetRegisterDto
                    {
                        EmployeeId = g.Key,
                        EmployeeCode = firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeFirstName ?? "Not Provided"} {firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeLastName ?? "Not Provided"}",
                        Movements = g.Select(m => new MovementDto
                        {
                            MovementID = m.MovementID,
                            Time = ConvertUtcToTimezone(m.MovementTime, companyTimezone), // Convert UTC to company timezone
                            Type = m.MovementType,
                        }).OrderBy(mv => mv.Time).ToList()
                    };
                })
                .OrderBy(e => e.EmployeeName)
                .ToList();

            if (!groupedMovements.Any())
                throw new Exception("No records found.");

            return groupedMovements;
        }





        public async Task<EmployeeMovemenetRegisterDto> EmployeeMovementRegisterByEmployeeIdAsync(Guid employeeId, DateTime startDate, DateTime endDate)
        {
            var movementData = await _attendence.GetEmployeeMovementsByEmployeeIdAsync(employeeId, startDate, endDate);

            if (movementData == null || movementData.Count == 0)
                throw new Exception("No records found for this employee.");

            var group = movementData.GroupBy(m => m.EmployeeAttendanceSource.EmployeeId).First();

            var firstMovement = group.First();
            var company = firstMovement.EmployeeAttendanceSource?.EmployeeBasicDetail?.Company;
            var companyTimezone = company != null && !string.IsNullOrWhiteSpace(company.Timezone)
                ? GetCompanyTimezone(company.Timezone)
                : IndianZone; // Fallback to IST

            var result = new EmployeeMovemenetRegisterDto
            {
                EmployeeId = group.Key,
                EmployeeCode = firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeCode ?? "Not Provided",
                EmployeeName = $"{firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeFirstName ?? "Not Provided"} {firstMovement.EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeLastName ?? "Not Provided"}",

                Movements = group.Select(m => new MovementDto
                {
                    MovementID = m.MovementID,
                    Time = ConvertUtcToTimezone(m.MovementTime, companyTimezone), // Convert UTC to company timezone
                    Type = m.MovementType,
                    SourceID = m.EmployeeAttendanceSource?.AttendenceSource?.SourceID ?? Guid.Empty,
                    SourceName = m.EmployeeAttendanceSource?.AttendenceSource?.Name ?? "Not Available"
                })
                .OrderBy(m => m.Time)
                .ToList()
            };

            return result;
        }








        public async Task<AttendencePolicyDto> AddPolicyAsync(AttendencePolicyDto policy)
        {
            if (policy.LateInToHalfDay <= 0 || policy.EarlyOutToHalfDay <= 0)
                throw new System.Exception("LateInToHalfDay & EarlyOutToHalfDay must be > 0");

            // Deactivate all existing policies (only one policy can be active at a time)
            await _attendence.DeactivateAllPoliciesAsync();

            var entity = _mapper.Map<AttendencePolicy>(policy);
            // Ensure the new policy is set as active
            entity.Status = 1;

            var createdEntity = await _attendence.CreatePolicyAsync(entity);
            return _mapper.Map<AttendencePolicyDto>(createdEntity);

        }

        public async Task<List<AttendencePolicyDto>> GetPoliciesAsync()
        {
            var entities = await _attendence.GetAllPoliciesAsync();
            return _mapper.Map<List<AttendencePolicyDto>>(entities);
        }

        public async Task<AttendencePolicyDto?> GetPolicyByIdAsync(Guid id)
        {
            var policy = await _attendence.GetPolicyByIdAsync(id);
            return policy == null ? null : MapToDTO(policy);
        }

        public async Task<AttendencePolicyDto?> UpdatePolicyAsync(AttendencePolicyDto policyDto)
        {
            var existing = await _attendence.GetPolicyByIdAsync(policyDto.PolicyId);
            if (existing == null)
                return null;

            existing.LateInToHalfDay = policyDto.LateInToHalfDay;
            existing.EarlyOutToHalfDay = policyDto.EarlyOutToHalfDay;
            existing.HalfDaysToLeave = policyDto.HalfDaysToLeave;
            existing.UninformedLeaveDeduction = policyDto.UninformedLeaveDeduction;
            existing.Status = policyDto.Status;

            var updated = await _attendence.UpdatePolicyAsync(existing);
            return MapToDTO(updated);
        }

        private AttendencePolicyDto MapToDTO(AttendencePolicy model) => new()
        {
            PolicyId = model.PolicyId,
            LateInToHalfDay = model.LateInToHalfDay,
            EarlyOutToHalfDay = model.EarlyOutToHalfDay,
            HalfDaysToLeave = model.HalfDaysToLeave,
            UninformedLeaveDeduction = model.UninformedLeaveDeduction,
            Status = model.Status
        };

        public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime date)
        {
            var data = await _attendence.EvaluateAttendance(shiftId, date);
            return data;

        }

        public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime fromDate, DateTime toDate)
        {
            var data = await _attendence.EvaluateAttendance(shiftId, fromDate, toDate);
            return data;
        }

        public async Task<List<EmployeeAttendanceDailyDetailResponseDto>> EvaluateAttendanceWithLocalTime(Guid shiftId, DateTime date)
        {
            var data = await _attendence.EvaluateAttendance(shiftId, date);
            
            var result = new List<EmployeeAttendanceDailyDetailResponseDto>();
            
            // Get shift information for aggregations
            string shiftName = null;
            if (data.Any() && data.First().Shift != null)
            {
                shiftName = data.First().Shift.ShiftName;
            }
            
            // Get actual count of employees allocated to the shift for this date
            int noOfEmployeesInShift = await _attendence.GetEmployeesCountInShiftAsync(shiftId, date);
            
            // Calculate total employees in shift (use actual count from shift allocations)
            int totalEmployeesInShift = noOfEmployeesInShift > 0 ? noOfEmployeesInShift : data.Count;
            
            // Calculate present employees (Present, Late In, Early Out, Half Day)
            var presentStatuses = new[] { "Present", "Late In", "Early Out", "Half Day" };
            int totalEmployeesPresentInShift = data.Count(r => 
                r.DayStatus != null && presentStatuses.Contains(r.DayStatus));
            
            // Calculate absent employees (total in shift minus present)
            int absentInShift = totalEmployeesInShift - totalEmployeesPresentInShift;
            
            foreach (var record in data)
            {
                // Get company timezone from employee
                var employee = record.EmployeeBasicDetails;
                var companyTimezone = employee?.Company?.Timezone;
                
                // Convert epoch to local timezone
                var inTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(record.InTime, companyTimezone);
                var outTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(record.OutTime, companyTimezone);
                
                // Build employee name
                var employeeName = string.Empty;
                if (employee != null)
                {
                    var nameParts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeFirstName))
                        nameParts.Add(employee.EmployeeFirstName);
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeMiddleName))
                        nameParts.Add(employee.EmployeeMiddleName);
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeLastName))
                        nameParts.Add(employee.EmployeeLastName);
                    employeeName = string.Join(" ", nameParts).Trim();
                }
                
                result.Add(new EmployeeAttendanceDailyDetailResponseDto
                {
                    EmployeeAttendanceDailyDetailId = record.EmployeeAttendanceDailyDetailId,
                    EmployeeId = record.EmployeeId,
                    ShiftID = record.ShiftID,
                    LateIn = record.LateIn,
                    EarlyOut = record.EarlyOut,
                    HalfDays = record.HalfDays,
                    InTime = inTimeLocal,
                    OutTime = outTimeLocal,
                    TotalHours = record.TotalHours,
                    DayType = record.DayType,
                    DayStatus = record.DayStatus,
                    AttendanceDate = record.AttendanceDate,
                    EmployeeName = employeeName,
                    EmployeeCode = employee?.EmployeeCode ?? string.Empty,
                    ShiftName = shiftName ?? string.Empty,
                    NoOfEmployeesInShift = totalEmployeesInShift,
                    TotalEmployeesPresentInShift = totalEmployeesPresentInShift,
                    AbsentInShift = absentInShift
                });
            }
            
            return result;
        }

        public async Task<List<EmployeeAttendanceDailyDetailResponseDto>> EvaluateAttendanceWithLocalTime(Guid shiftId, DateTime fromDate, DateTime toDate)
        {
            var data = await _attendence.EvaluateAttendance(shiftId, fromDate, toDate);
            
            var result = new List<EmployeeAttendanceDailyDetailResponseDto>();
            
            if (!data.Any())
                return result;
            
            // Get shift information for aggregations
            string shiftName = null;
            if (data.First().Shift != null)
            {
                shiftName = data.First().Shift.ShiftName;
            }
            
            // Group data by date for aggregations per date
            var dataByDate = data.GroupBy(d => d.AttendanceDate.Date).ToList();
            
            foreach (var record in data)
            {
                // Get company timezone from employee
                var employee = record.EmployeeBasicDetails;
                var companyTimezone = employee?.Company?.Timezone;
                
                // Convert epoch to local timezone
                var inTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(record.InTime, companyTimezone);
                var outTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(record.OutTime, companyTimezone);
                
                // Build employee name
                var employeeName = string.Empty;
                if (employee != null)
                {
                    var nameParts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeFirstName))
                        nameParts.Add(employee.EmployeeFirstName);
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeMiddleName))
                        nameParts.Add(employee.EmployeeMiddleName);
                    if (!string.IsNullOrWhiteSpace(employee.EmployeeLastName))
                        nameParts.Add(employee.EmployeeLastName);
                    employeeName = string.Join(" ", nameParts).Trim();
                }
                
                // Calculate aggregations for this specific date
                var dateData = dataByDate.FirstOrDefault(g => g.Key == record.AttendanceDate.Date);
                var dateRecords = dateData?.ToList() ?? new List<EmployeeAttendanceDailyDetail>();
                
                // Get actual count of employees allocated to the shift for this date
                int noOfEmployeesInShift = await _attendence.GetEmployeesCountInShiftAsync(shiftId, record.AttendanceDate);
                
                // Calculate total employees in shift (use actual count from shift allocations)
                int totalEmployeesInShift = noOfEmployeesInShift > 0 ? noOfEmployeesInShift : dateRecords.Count;
                
                // Calculate present employees (Present, Late In, Early Out, Half Day)
                var presentStatuses = new[] { "Present", "Late In", "Early Out", "Half Day" };
                int totalEmployeesPresentInShift = dateRecords.Count(r => 
                    r.DayStatus != null && presentStatuses.Contains(r.DayStatus));
                
                // Calculate absent employees (total in shift minus present)
                int absentInShift = totalEmployeesInShift - totalEmployeesPresentInShift;
                
                result.Add(new EmployeeAttendanceDailyDetailResponseDto
                {
                    EmployeeAttendanceDailyDetailId = record.EmployeeAttendanceDailyDetailId,
                    EmployeeId = record.EmployeeId,
                    ShiftID = record.ShiftID,
                    LateIn = record.LateIn,
                    EarlyOut = record.EarlyOut,
                    HalfDays = record.HalfDays,
                    InTime = inTimeLocal,
                    OutTime = outTimeLocal,
                    TotalHours = record.TotalHours,
                    DayType = record.DayType,
                    DayStatus = record.DayStatus,
                    AttendanceDate = record.AttendanceDate,
                    EmployeeName = employeeName,
                    EmployeeCode = employee?.EmployeeCode ?? string.Empty,
                    ShiftName = shiftName ?? string.Empty,
                    NoOfEmployeesInShift = totalEmployeesInShift,
                    TotalEmployeesPresentInShift = totalEmployeesPresentInShift,
                    AbsentInShift = absentInShift
                });
            }
            
            return result;
        }

        //public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(List<Guid> shiftIds, DateTime date)
        //{
        //    return await _attendence.EvaluateAttendance(shiftIds, date);
        //}

        public async Task<EmployeeAttendencepolicy> GetPolicy(Guid employeeId, int month, int year)
        {
            var data = await _attendence.GetPolicy(employeeId, month, year);
            return data;
        }

        public async Task<List<AttendanceDtos>> EvaluateMonthlyAttendanceByEmployee(Guid employeeId, int month, int year)
        {
            var data = await _attendence.EvaluateMonthlyAttendanceByEmployee(employeeId, month, year);
            return data;
        }
        //Employee Daily Summary-----------------------------------------
        public async Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementSummary(Guid? companyBranchId = null)
        {
            try
            {
                var movements = await _attendence.EmployeeDailySummary(companyBranchId);

                if (movements == null || !movements.Any())
                {
                    throw new Exception("No records found");
                }

                var employeeSummaries = movements
                    .GroupBy(m => m.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeId)
                    .Select(g => new EmployeeDailySummaryDto
                    {
                        EmployeeId = g.Key,
                        MovementID = g.First().MovementID,
                        SourceID = g.First().EmployeeAttendanceSource.SourceID,
                        MovementTime = g.First().MovementTime,
                        ManagerId = g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.ManagerId ?? Guid.Empty,
                        ManagerName = $"{g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.Manager?.EmployeeFirstName ?? "Not Provided"} " +
                      $"{g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.Manager?.EmployeeLastName ?? "Not Provided"}",


                        EmployeeCode = g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeFirstName ?? "Not Provided"} " +
                                       $"{g.First().EmployeeAttendanceSource.EmployeeBasicDetail?.EmployeeLastName ?? "Not Provided"}",

                        FirstIn = g.Where(m => m.MovementType == "In")
                                   .OrderBy(m => m.MovementTime)
                                   .FirstOrDefault()?.MovementTime.ToString("hh:mm tt") ?? "Not Available",

                        LastOut = g.Where(m => m.MovementType == "Out")
                                    .OrderByDescending(m => m.MovementTime)
                                    .FirstOrDefault()?.MovementTime.ToString("hh:mm tt") ?? "Not Available",
                        TotalHours = CalculateTotalHours(
                            g.Where(m => m.MovementType == "In")
                             .OrderBy(m => m.MovementTime)
                             .FirstOrDefault()?.MovementTime,
                            g.Where(m => m.MovementType == "Out")
                             .OrderByDescending(m => m.MovementTime)
                             .FirstOrDefault()?.MovementTime
                        )
                    }).ToList();

                return employeeSummaries;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                throw;
            }
        }


        private string CalculateTotalHours(DateTime? firstIn, DateTime? lastOut)
        {
            if (firstIn.HasValue && lastOut.HasValue)
            {
                var duration = lastOut.Value - firstIn.Value;
                return duration.ToString(@"hh\:mm");
            }
            return "Not Available";
        }


        //managerbyid


        public async Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        {
            var employeeMovements = await _attendence.GetEmployeeMovementsByManagerIdAsync(managerId);

            return employeeMovements.Select(em => new EmployeeDailySummaryDto
            {
                EmployeeId = em.EmployeeAttendanceSource.EmployeeId,
                EmployeeCode = em.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeCode,
                EmployeeName = $"{em.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeFirstName} {em.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeLastName}",
                ManagerId = em.EmployeeAttendanceSource.EmployeeBasicDetail.ManagerId ?? Guid.Empty,
                ManagerName = em.EmployeeAttendanceSource.EmployeeBasicDetail.Manager != null
                    ? $"{em.EmployeeAttendanceSource.EmployeeBasicDetail.Manager.EmployeeFirstName} {em.EmployeeAttendanceSource.EmployeeBasicDetail.Manager.EmployeeLastName}"
                    : "No Manager",
                MovementID = em.MovementID,
                SourceID = em.EmployeeAttendanceSource.SourceID,
                MovementTime = em.MovementTime,

            }).ToList();
        }





        // Holiday master---------------------------------------

        public async Task AddholidayMaster(HolidayMasterDto masterDto)
        {
            var Master = _mapper.Map<HolidayMaster>(masterDto);
            await _attendence.AddholidayMaster(Master);
        }

        public async Task<List<HolidayMasterDto>> BulkCreateHolidayMaster(List<HolidayMasterDto> masterDtos)
        {
            if (masterDtos == null || !masterDtos.Any())
            {
                return new List<HolidayMasterDto>();
            }

            var masters = _mapper.Map<List<HolidayMaster>>(masterDtos);
            var result = await _attendence.BulkCreateHolidayMaster(masters);
            return _mapper.Map<List<HolidayMasterDto>>(result);
        }

        public async Task<HolidayMasterResponseDto> GetAllmasterbyid(Guid id)
        {
            var attendence = await _attendence.GetAllmasterbyid(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<HolidayMasterResponseDto>(attendence);
        }

        public async Task<IEnumerable<HolidayMasterResponseDto>> GetAlHolidayMAsterAsync(Guid? companyBranchId = null)
        {
            var Master = await _attendence.GetAlHolidayMAsterAsync(companyBranchId);

            var holidayGroups = Master
                .GroupBy(h => h.HolidayType)
                .Select(g => new
                {
                    HolidayType = g.Key,
                    Count = g.Count(),
                    Holidays = g.ToList()
                })
                .ToList();

            int totalHolidayCount = Master.Count();
            var MasterDto = new List<HolidayMasterResponseDto>();
            foreach (var group in holidayGroups)
            {
                foreach (var holiday in group.Holidays)
                {
                    var holidayDto = _mapper.Map<HolidayMasterResponseDto>(holiday);
                    holidayDto.HolidayTypeCount = group.Count;
                    holidayDto.TotalHolidayCount = totalHolidayCount;
                    MasterDto.Add(holidayDto);
                }
            }

            return MasterDto;
        }



        public async Task<IEnumerable<HolidayMasterDto>> GetAlHolidayMAsterAsyncc()
        {
            var Master = await _attendence.GetAlHolidayMAsterAsync();
            var Masterdto = _mapper.Map<IEnumerable<HolidayMasterDto>>(Master);
            return Masterdto;
        }

        public async Task UpdateHolidayMasterAsync(Guid id, HolidayMasterDto holidatmasterdto)
        {
            var Master = await _attendence.GetAllmasterbyid(id);
            if (Master == null)
            {
                return;
            }

            _mapper.Map(holidatmasterdto, Master);

            await _attendence.UpdateHolidayMasterAsync(Master);
        }


        public async Task DeleteholidayMaster(Guid id)
        {
            await _attendence.DeleteholidayMaster(id);
        }

        //RegularizationType master
        public async Task AddRegularizationTypeMaster(RegularizationTypeMasterDto Requestdto)
        {
            var Master = _mapper.Map<RegularizationTypeMaster>(Requestdto);
            await _attendence.AddRegularizationTypeMaster(Master);
        }


        public async Task UpdateRegularizationMasterAsync(Guid id, RegularizationTypeMasterDto Requestdto)
        {
            var Master = await _attendence.GetARegularizationTypeMasterid(id);
            if (Master == null)
            {
                return;
            }
            _mapper.Map(Requestdto, Master);

            await _attendence.UpdateRegularizationTypeMaster(Master);
        }


        public async Task<RegularizationTypeMasterDto> GetARegularizationTypeMasterid(Guid id)
        {
            var attendence = await _attendence.GetARegularizationTypeMasterid(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<RegularizationTypeMasterDto>(attendence);
        }


        public async Task<List<RegularizationTypeMasterDto>> GetRegularizationTypeMaster()
        {
            var movements = await _attendence.GetRegularizationTypeMaster();
            return _mapper.Map<List<RegularizationTypeMasterDto>>(movements);
        }


        public async Task AddRegularizationRequest(AttendanceRegularizationRequestsDto requestDto)
        {
            var master = _mapper.Map<AttendanceRegularizationRequest>(requestDto);
            
            // Retrieve employee details for probation check
            var employee = await _attendence.GetEmployeeByIdAsync(master.EmployeeId);
            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            // Probation check for regularization request
            if (employee.DateOfJoining.HasValue)
            {
                var branchProbationSetting = await _branchProbationSetting_DL.GetBranchProbationSettingByCompanyBranchIdAsync(
                    employee.CompanyBranchId, 
                    employee.DepartmentId, 
                    employee.DesignationId);

                if (branchProbationSetting != null && branchProbationSetting.IsProbationMandatory)
                {
                    var probationEndDate = employee.DateOfJoining.Value.AddDays(branchProbationSetting.ProbationPeriodDays);
                    if (DateTime.Today < probationEndDate)
                    {
                        master.RequestStatus = "Rejected (Probation Period)";
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(master.RequestStatus))
                        {
                            master.RequestStatus = "Pending";
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(master.RequestStatus))
                    {
                        master.RequestStatus = "Pending";
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(master.RequestStatus))
                {
                    master.RequestStatus = "Pending";
                }
            }

            await _attendence.AddRegularizationRequest(master);
        }
        public async Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetAllRegularizationRequest()
        {
            var entities = await _attendence.GetAllRegularizationRequest();
            return _mapper.Map<IEnumerable<AttendanceRegularizationRequestsDto>>(entities);
        }

        public async Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetRegularizationRequestByEmployeeId(Guid employeeId)
        {
            var entities = await _attendence.GetRegularizationRequestByEmployeeId(employeeId);
            return _mapper.Map<IEnumerable<AttendanceRegularizationRequestsDto>>(entities);
        }

        public async Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetRegularizationRequestByManagerId(Guid managerId)
        {
            var entities = await _attendence.GetRegularizationRequestByManagerId(managerId);
            return _mapper.Map<IEnumerable<AttendanceRegularizationRequestsDto>>(entities);
        }

        public async Task<bool> ApproveRegularizationRequestAsync(Guid requestId, string approvedBy)
        {
            using (var transaction = await _attendence.BeginTransactionAsync())
            {
                var request = await _attendence.GetRegularizationRequestByIdAsync(requestId);
                if (request == null || request.RequestStatus == "Approved")
                    return false;

                request.RequestStatus = "Approved";
                request.ApprovedBy = approvedBy;
                request.ApprovedDate = DateTime.UtcNow;

                await _attendence.UpdateRegularizationRequestAsync(request);
                await _attendence.UpdateEmployeeAttendanceFromRegularizationAsync(request);

                await transaction.CommitAsync();
                return true;
            }
        }
        public async Task AddLeaveMasterAsync(Leavemasterdto dto)
        {
            var Master = _mapper.Map<LeaveTypeMaster>(dto);
            await _attendence.AddLeaveMasterAsync(Master);

        }


        public async Task<IEnumerable<Leavemasterdto>> GetAllLeaveMasterAsync()
        {
            var Master = await _attendence.GetAllLeaveMasterAsync();
            var Masterdto = _mapper.Map<IEnumerable<Leavemasterdto>>(Master);
            return Masterdto;
        }

        public async Task<Leavemasterdto> GetAllLeaveMasterbyid(Guid id)
        {
            var attendence = await _attendence.GetAllLeaveMasterbyid(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<Leavemasterdto>(attendence);
        }


        public async Task UpdateLeaveMasterAsync(Guid id, Leavemasterdto leavemasterdto)
        {
            var Master = await _attendence.GetAllLeaveMasterbyid(id);
            if (Master == null)
            {
                return;
            }

            _mapper.Map(leavemasterdto, Master);

            await _attendence.UpdateLeaveMasterAsync(Master);
        }

        //Employee Dashboard 
        public async Task<List<ManagerApprovelDto>> GetAllEmployeedashboard()
        {

            var attendanceRequests = await _attendence.GetAlllEmployeeDashboard();

            if (attendanceRequests == null || !attendanceRequests.Any())
            {
                throw new Exception("No Records found");
            }

            var managerApprovals = attendanceRequests.Select(a => new ManagerApprovelDto
            {
                RegularizationRequestId = a.RegularizationRequestId,
                EmployeeId = a.EmployeeBasicDetails.EmployeeId,
                EmployeeFirstName = a.EmployeeBasicDetails.EmployeeFirstName,
                EmployeeMiddleName = a.EmployeeBasicDetails.EmployeeMiddleName,
                EmployeeLastName = a.EmployeeBasicDetails.EmployeeLastName,
                RegularizationTypeName = a.RegularizationTypeMasters.RegularizationTypeName,
                DateOfRegularization = a.StartDate,
                ReasonForRegularization = a.ReasonForRegularization,
                RegularizationTypeId = a.RegularizationTypeId,
                ApproverStatus = a.RegularizationTypeMasters.Status == 0 ? 1 : 0,
                Status = a.RegularizationTypeMasters.Status,
                Manager = a.EmployeeBasicDetails.Manager != null ? new EmployeeBasicDetail
                {
                    EmployeeId = a.EmployeeBasicDetails.Manager.EmployeeId,
                    EmployeeFirstName = a.EmployeeBasicDetails.Manager.EmployeeFirstName,
                    EmployeeMiddleName = a.EmployeeBasicDetails.Manager.EmployeeMiddleName,
                    EmployeeLastName = a.EmployeeBasicDetails.Manager.EmployeeLastName,
                    EmployeeCode = a.EmployeeBasicDetails.Manager.EmployeeCode,
                    ManagerId = a.EmployeeBasicDetails.Manager.ManagerId
                } : null,

            }).ToList();

            return managerApprovals;
        }

        //leaverequeststatus
        public enum LeaveRequestStatusEnum
        {
            Pending = 0,
            Approved = 1,
            Rejected = 2
        }

        ///leave Apply

        public async Task AddleaveApply(LeaveapplyDto dto)
        {
            var leave = _mapper.Map<LeaveApply>(dto);

            // Retrieve employee details
            var employee = await _attendence.GetEmployeeByIdAsync(leave.EmployeeId);
            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            // Check for rejected leaves overlapping
            var rejectedLeaves = await _attendence.GetRejectedLeavesByEmployeeIdAsync(leave.EmployeeId);
            foreach (var rejected in rejectedLeaves)
            {
                if (!(leave.Enddate < rejected.Startdate || leave.Startdate > rejected.Enddate))
                {
                    throw new Exception("You cannot reapply for dates that were already rejected or approved.");
                }
            }

            // Probation check - Fixed logic
            if (employee.DateOfJoining.HasValue)
            {
                var branchProbationSetting = await _branchProbationSetting_DL.GetBranchProbationSettingByCompanyBranchIdAsync(
                    employee.CompanyBranchId, 
                    employee.DepartmentId, 
                    employee.DesignationId);

                if (branchProbationSetting != null && branchProbationSetting.IsProbationMandatory)
                {
                    var probationEndDate = employee.DateOfJoining.Value.AddDays(branchProbationSetting.ProbationPeriodDays);
                    if (DateTime.Today < probationEndDate)
                    {
                        leave.RequestStatus = "Rejected (Probation Period)";
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(leave.RequestStatus))
                        {
                            leave.RequestStatus = "Pending";
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(leave.RequestStatus))
                    {
                        leave.RequestStatus = "Pending";
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(leave.RequestStatus))
                {
                    leave.RequestStatus = "Pending";
                }
            }

            // Use transaction to ensure atomic operation
            using (var transaction = await _attendence.BeginTransactionAsync())
            {
                try
                {
                    var updated = await _attendence.UpdateEmployeeLeaveCountsAsync(
                        leave.EmployeeId,
                        leave.LeaveTypeMasterId.Value,
                        leave.Startdate,
                        leave.Enddate);

                    if (!updated)
                    {
                        throw new Exception("Leave counts could not be updated.");
                    }

                    await _attendence.AddLeaveApplyAsync(leave);

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
        public async Task CarryForwardLeavesAsync(Guid previousYearId, Guid newYearId)
        {
            var allEmployees = await _attendence.GetAllEmployeesAsync();
            var allLeaveTypes = await _attendence.GetAllLeaveTypesAsync();

            foreach (var employee in allEmployees)
            {
                foreach (var leaveType in allLeaveTypes)
                {
                    if (leaveType.Carryforward == 0) continue;

                    var prevLeaveDetail = await _attendence.GetEmployeeLeaveDetailsAsync(employee.EmployeeId, leaveType.LeaveTypeMasterId, previousYearId);
                    if (prevLeaveDetail == null) continue;

                    int carryBalance = Convert.ToInt32(prevLeaveDetail.TotalAvailable);


                    var newLeaveDetail = await _attendence.GetEmployeeLeaveDetailsAsync(employee.EmployeeId, leaveType.LeaveTypeMasterId, newYearId);

                    if (newLeaveDetail == null)
                    {
                        newLeaveDetail = new EmployeeleaveDetail
                        {
                            EmployeeId = employee.EmployeeId,
                            LeaveTypeMasterId = leaveType.LeaveTypeMasterId,
                            LeaveYearId = newYearId,
                            TotalEntitlement = carryBalance,
                            TotalAvailable = carryBalance,
                            CreatedDate = DateTime.Now
                        };
                        await _attendence.AddEmployeeLeaveDetailsAsync(newLeaveDetail);
                    }
                    else
                    {
                        newLeaveDetail.TotalEntitlement += carryBalance;
                        newLeaveDetail.TotalAvailable += carryBalance;
                        newLeaveDetail.ModifiedDate = DateTime.Now;

                        await _attendence.UpdateEmployeeLeaveDetailsAsync(newLeaveDetail);
                    }
                }
            }
        }



        public async Task<IEnumerable<LeaveapplyDto>> GetAllLeaveApply()
        {
            var leave = await _attendence.GetAllLeaveApplications();
            var leavedto = _mapper.Map<IEnumerable<LeaveapplyDto>>(leave);

            return leavedto;
        }



        public async Task<LeaveapplyDto> GetAllLeaveApply(Guid LeaveApplyId)
        {
            var attendence = await _attendence.GetLeaveApplicationById(LeaveApplyId);
            if (attendence == null)
            {
                return null;

            }

            return _mapper.Map<LeaveapplyDto>(attendence);
        }


        public async Task<List<LeaveapplyResponseDto>> GetEmployeeLeaveDetails(Guid employeeId, Guid? leaveYearId = null)
        {
            var leaveApplications = await _attendence.GetEmployeeLeaveDetails(employeeId, leaveYearId);

            if (leaveApplications == null || !leaveApplications.Any())
            {
                return new List<LeaveapplyResponseDto>();
            }

            var leaveDtos = new List<LeaveapplyResponseDto>();

            foreach (var leave in leaveApplications)
            {
                if (leave.LeaveTypeMaster != null)
                {
                    leaveDtos.Add(new LeaveapplyResponseDto
                    {
                        LeaveApplyId = leave.LeaveApplyId,
                        EmployeeId = leave.EmployeeId,
                        StartDate = leave.Startdate,
                        EndDate = leave.Enddate,
                        TotalDays = (leave.Enddate - leave.Startdate).Days + 1,
                        RequestStatus = leave.RequestStatus,
                        LeaveTypeName = leave.LeaveTypeMaster.LeaveTypeName,
                        EmployeeCode = leave.EmployeeBasicDetails?.EmployeeCode,
                        EmployeeName = leave.EmployeeBasicDetails != null
                            ? $"{leave.EmployeeBasicDetails.EmployeeFirstName} {leave.EmployeeBasicDetails.EmployeeMiddleName ?? ""} {leave.EmployeeBasicDetails.EmployeeLastName ?? ""}".Trim()
                            : null
                    });
                }
            }

            return leaveDtos;
        }




        public async Task AddLeaveDetailAsync(EmployeeleavedetailDto dto)
        {
            
            var leave = _mapper.Map<EmployeeleaveDetail>(dto);
            await _attendence.AddLeaveDetailsAsync(leave);
        }

        public async Task<List<EmployeeleavedetailDto>> AddLeaveDetailsBulkAsync(List<EmployeeleavedetailDto> dtos)
        {
            if (dtos == null || !dtos.Any())
            {
                return new List<EmployeeleavedetailDto>();
            }

            var leaveDetails = _mapper.Map<List<EmployeeleaveDetail>>(dtos);
            var result = await _attendence.AddLeaveDetailsBulkAsync(leaveDetails);
            
            return _mapper.Map<List<EmployeeleavedetailDto>>(result);
        }



        public async Task<List<EmployeeleavedetailResponseDto>> GetAllLeaveDetails()
        {
            var data = await _attendence.GetAllLeavedetails();

            return data.Select(x => new EmployeeleavedetailResponseDto
            {
                EmployeeleaveDetailID = x.EmployeeleaveDetailID,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeBasicDetail != null
                    ? $"{x.EmployeeBasicDetail.EmployeeFirstName} {x.EmployeeBasicDetail.EmployeeMiddleName ?? ""} {x.EmployeeBasicDetail.EmployeeLastName ?? ""}".Trim()
                    : null,
                EmployeeCode = x.EmployeeBasicDetail?.EmployeeCode,
                LeaveYearId = x.LeaveYearId,
                LeaveTypeMasterId = x.LeaveTypeMasterId,
                LeaveTypeName = x.LeaveTypeMaster?.LeaveTypeName,
                TotalEntitlement = x.TotalEntitlement,
                TotalEcumulated = x.TotalEcumulated ?? 0,
                Availed = x.Availed,
                TotalAvailable = x.TotalAvailable,
                TotalApplied = x.TotalApplied,
            }).ToList();
        }

        public async Task<List<EmployeeleavedetailResponseDto>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid)
        {
            var data = await _attendence.GetAllLeavedetailsbyEmployeeid(Employeeid);

            return data.Select(x => new EmployeeleavedetailResponseDto
            {
                EmployeeleaveDetailID = x.EmployeeleaveDetailID,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeBasicDetail?.EmployeeFirstName,
                LeaveYearId = x.LeaveYearId,
                LeaveTypeMasterId = x.LeaveTypeMasterId,
                LeaveTypeName = x.LeaveTypeMaster?.LeaveTypeName,
                TotalEntitlement = x.TotalEntitlement,
                TotalEcumulated = x.TotalEcumulated,
                Availed = x.Availed,
                TotalAvailable = x.TotalAvailable,
                TotalApplied = x.TotalApplied,
            }).ToList();
        }

        public async Task<List<EmployeeleavedetailResponseDto>> GetAllLeavedetailsbyEmployeeLeaveDetailId(Guid EmployeeleaveDetailID)
        {
            var data = await _attendence.GetAllLeavedetailsbyEmployeeLeaveDetailId(EmployeeleaveDetailID);

            return data.Select(x => new EmployeeleavedetailResponseDto
            {
                EmployeeleaveDetailID = x.EmployeeleaveDetailID,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeBasicDetail?.EmployeeFirstName,
                LeaveYearId = x.LeaveYearId,
                LeaveTypeMasterId = x.LeaveTypeMasterId,
                LeaveTypeName = x.LeaveTypeMaster?.LeaveTypeName,
                TotalEntitlement = x.TotalEntitlement,
                TotalEcumulated = x.TotalEcumulated,
                Availed = x.Availed,
                TotalAvailable = x.TotalAvailable,
                TotalApplied = x.TotalApplied,
            }).ToList();
        }

        public async Task<bool> UpdateLeaveDetailAsync(EmployeeleavedetailDto dto)
        {
            var existingLeave = await _attendence.GetLeaveDetailByIdAsync(dto.EmployeeleaveDetailID);
            if (existingLeave == null)
                return false;

            existingLeave.EmployeeId = dto.EmployeeId;
            existingLeave.LeaveYearId = dto.LeaveYearId;
            existingLeave.LeaveTypeMasterId = dto.LeaveTypeMasterId;
            existingLeave.TotalEntitlement = dto.TotalEntitlement;
            existingLeave.TotalEcumulated = dto.TotalEcumulated;
            existingLeave.Availed = dto.Availed;
            existingLeave.TotalAvailable = dto.TotalAvailable;
            existingLeave.TotalApplied = dto.TotalApplied;

            await _attendence.UpdateLeaveDetailsAsync(existingLeave);
            return true;
        }


        public async Task<bool> UpdateLeaveRequestStatusAsync(Guid id, string? status)
        {
            return await _attendence.UpdateLeaveRequestStatusAsync(id, status);
        }


        public async Task<List<LeaveapplyResponseDto>> GetleaveRequestsByManagerIdAsync(Guid managerId)
        {
            List<LeaveApply> employeeLoanRequestsFromDb = await _attendence.GetleaveRequestsByManagerIdAsync(managerId);
            List<LeaveapplyResponseDto> employeeLoanResponseDtos = _mapper.Map<List<LeaveapplyResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }



        public async Task<List<LeaveapplyResponseDto>> GetAllLeaveAction()
        {
            List<LeaveApply> employeeLoanRequestsFromDb = await _attendence.GetAllLeaveAction();
            List<LeaveapplyResponseDto> employeeLoanResponseDtos = _mapper.Map<List<LeaveapplyResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }


        public async Task<List<DailyAttendanceDto>> GetEmployeeAttendanceAsync(Guid employeeId, string month, string year)
        {
            return await _attendence.GetEmployeeAttendanceSummaryAsync(employeeId, month, year);
        }

        public async Task<Dictionary<Guid, List<DailyAttendanceDto>>> GetTeamAttendanceSummaryAsync(Guid managerId, string month, string year)
        {
            var result = await _attendence.GetTeamAttendanceSummaryAsync(managerId, month, year);

            return result;
        }


        public async Task<string> SaveEmployeeAttendanceAsync(Guid employeeId, string month, string year, Guid? BranchOTSettingID = null)
        {
            return await _attendence.SaveEmployeeMonthlyAttendanceAsync(employeeId, month, year, BranchOTSettingID);
        }

        public async Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year)
        {
            return await _attendence.SaveAllEmployeesMonthlyAttendanceParallelAsync(month, year);
        }




        public async Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAttendanceListAsync(Guid employeeId, string month, string year)
        {
            var attendances = await _attendence.GetEmployeeMonthlyAttendanceListAsync(employeeId, month, year);

            var result = attendances.Select(e => new EmployeeAttendanceFieldDto
            {
                EmployeeAttendanceId = e.EmployeeAttendanceId,
                EmployeeId = e.EmployeeId,
                AttendanceMonth = e.AttendanceMonth,
                AttendanceYear = e.AttendanceYear,
                WorkingDays = e.WorkingDays,
                PresentDays = e.PresentDays,
                AbsentDays = e.AbsentDays,
                Holidays = e.Holidays,
                WeekOffDays = e.WeekOffDays,
                LeavesAvailed = e.LeavesAvailed,
                TotalDaysPayable = e.TotalDaysPayable,
                AttendanceSourceEntry = e.AttendanceSourceEntry,
                EmployeeBasicDetailRequest = e.EmployeeBasicDetail != null ? new EmployeeBasicDetailRequestDto
                {
                    EmployeeId = e.EmployeeBasicDetail.EmployeeId,
                    EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeMiddleName = e.EmployeeBasicDetail.EmployeeMiddleName,
                    EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName,

                } : null
            }).ToList();

            return result;
        }


        public async Task<List<EmployeeAttendanceFieldDto>> GetAllEmployeeAttendanceListAsync(string month, string year)
        {

            var attendances = await _attendence.GetAttendanceByMonthYearAsync(month, year);

            var result = attendances.Select(e => new EmployeeAttendanceFieldDto
            {
                EmployeeAttendanceId = e.EmployeeAttendanceId,
                EmployeeId = e.EmployeeId,
                AttendanceMonth = e.AttendanceMonth,
                AttendanceYear = e.AttendanceYear,
                WorkingDays = e.WorkingDays,
                PresentDays = e.PresentDays,
                AbsentDays = e.AbsentDays,
                Holidays = e.Holidays,
                WeekOffDays = e.WeekOffDays,
                LeavesAvailed = e.LeavesAvailed,
                TotalDaysPayable = e.TotalDaysPayable,

                EmployeeBasicDetailRequest = e.EmployeeBasicDetail != null ? new EmployeeBasicDetailRequestDto
                {
                    EmployeeId = e.EmployeeBasicDetail.EmployeeId,
                    EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeMiddleName = e.EmployeeBasicDetail.EmployeeMiddleName,
                    EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName
                } : null
            }).ToList();

            return result;
        }

        /// <summary>
        /// Gets distinct month and year combinations from EmployeeAttendances table
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        public async Task<List<MonthYearDTO>> GetEmployeeAttendanceDistinctMonthYearAsync()
        {
            var result = await _attendence.GetEmployeeAttendanceDistinctMonthYearAsync();
            return result;
        }

        /// <summary>
        /// Gets distinct month and year combinations from employeeAttendanceDailyDetails table for a specific employee
        /// </summary>
        /// <param name="employeeId">Employee ID to filter by</param>
        /// <returns>List of distinct month and year combinations</returns>
        public async Task<List<MonthYearDTO>> GetEmployeeDailyAttendanceDistinctMonthYearAsync(Guid employeeId)
        {
            var result = await _attendence.GetEmployeeDailyAttendanceDistinctMonthYearAsync(employeeId);
            return result;
        }

        public async Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAndTeamAttendanceListAsync(Guid managerId, string month, string year)
        {
            var teamMemberIds = await _attendence.GetTeamMemberIdsAsync(managerId);

            if (!teamMemberIds.Contains(managerId))
            {
                teamMemberIds.Add(managerId);
            }

            var finalAttendanceList = new List<EmployeeAttendanceFieldDto>();

            foreach (var employeeId in teamMemberIds)
            {
                var attendances = await _attendence.GetEmployeeMonthlyAttendanceListAsync(employeeId, month, year);

                var result = attendances.Select(e => new EmployeeAttendanceFieldDto
                {
                    EmployeeAttendanceId = e.EmployeeAttendanceId,
                    AttendanceMonth = e.AttendanceMonth,
                    AttendanceYear = e.AttendanceYear,
                    WorkingDays = e.WorkingDays,
                    PresentDays = e.PresentDays,
                    AbsentDays = e.AbsentDays,
                    Holidays = e.Holidays,
                    WeekOffDays = e.WeekOffDays,
                    CompOffDays = e.CompOffDays,
                    LeavesAvailed = e.LeavesAvailed,
                    ArrearDays = e.ArrearDays,
                    TotalDaysPayable = e.TotalDaysPayable,
                    Status = e.Status,
                    EmployeeId = e.EmployeeId,
                    EmployeeBasicDetailRequest = e.EmployeeBasicDetail != null ? new EmployeeBasicDetailRequestDto
                    {
                        EmployeeId = e.EmployeeBasicDetail.EmployeeId,
                        EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                        EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = e.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName
                    } : null
                }).ToList();

                finalAttendanceList.AddRange(result);
            }

            return finalAttendanceList;
        }


        public async Task<bool> UpdateEmployeeLeaveCountsAsync(Guid employeeId, Guid leaveTypeId, DateTime startDate, DateTime endDate)
        {
            return await _attendence.UpdateEmployeeLeaveCountsAsync(employeeId, leaveTypeId, startDate, endDate);
        }



        public async Task<HrRegisterEmployeeDto> RegisterByHr(HrRegisterEmployeeDto model)
        {
            var data = await _attendence.RegisterByHr(model);
            return data;
        }

        public async Task<List<HrRegisterEmployeeDto>> RegisterByHrBulk(List<HrRegisterEmployeeDto> models)
        {
            var data = await _attendence.RegisterByHrBulk(models);
            return data;
        }

        public async Task<List<HrRegisterEmployeeDto>> GetEmployeesAsync()
        {
            var data = await _attendence.GetEmployeesAsync();
            return data;

        }

        public async Task<Guid> SaveBasicDetailAsync(EmployeeBasicdetaildto basicDetailDto, string submittedBy)
        {
            if (basicDetailDto == null)
                throw new ArgumentNullException(nameof(basicDetailDto));

            var result = await _attendence.SaveBasicDetailTempAsync(basicDetailDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(basicDetailDto.EmployeeId);
            return result;
        }

        public async Task<List<EmployeeBasicdetaildto>> GetEmployeeBasicDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeBasicDetailsByIdAsync(employeeId);
            return data;
        }

        public async Task<Guid> SaveEmployeeDetailsTempAsync(EmployeeCombinedDetailDto basicDetailDto, string submittedBy)
        {
            if (basicDetailDto == null)
                throw new ArgumentNullException(nameof(basicDetailDto));

            var result = await _attendence.SaveEmployeeDetailsTempAsync(basicDetailDto, submittedBy);
            var employeeId = basicDetailDto.BasicDetail?.EmployeeId 
                             ?? basicDetailDto.PersonalDetail?.EmployeeId 
                             ?? basicDetailDto.contactDetails?.EmployeeId 
                             ?? Guid.Empty;
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return result;
        }


        public async Task<bool> UpdateBasicDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBasicdetaildto basicDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateBasicDetailTempByEmployeeIdAsync(employeeId, basicDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<bool> UpdatepersonalDetailTempByEmployeeIdAsync(Guid employeeId, EmployeePersonalDetailsDto personalDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatepersonalDetailTempByEmployeeIdAsync(employeeId, personalDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<bool> UpdatecontactDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeContactDetailsDto contactDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatecontactDetailTempByEmployeeIdAsync(employeeId, contactDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<bool> UpdateAddressDetailTempByEmployeeIdAsync(Guid employeeId, AddressDetailRequestsDto addressDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateAddressDetailTempByEmployeeIdAsync(employeeId, addressDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<string> UpdateFamilyDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeFamilyDetailsDto> familyDetailDto, string modifiedBy)
        {
            var result = await _attendence.UpdateFamilyDetailTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return result;
        }

        public async Task<string> UpdateFamilycontactDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeContactDetaalFamilyDto> contactfamilydto, string modifiedBy)
        {
            var data = await _attendence.UpdateFamilycontactDetailTempByEmployeeIdAsync(employeeId, contactfamilydto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }



        public async Task<string> UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(Guid employeeId, List<EmployeeIdentificationProofsDto> IdentificationProofs, string modifiedBy)
        {
            var data = await _attendence.UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(employeeId, IdentificationProofs, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }




        public async Task UpdateOnboardingFromBatchAsync(string email)
        {
            await _attendence.UpdateOnboardingStatusFromTempBatchByEmailAsync(email);
        }




        public async Task<OnboardingStatusSummary> UpdateAllOnboardingStatusesFromTempBatchesAsync()
        {
            var data = await _attendence.UpdateAllOnboardingStatusesFromTempBatchesAsync();
            return data;
        }

        public async Task<OnboardingStatusSummary> UpdateOnboardingStatusFromTempBatchesAsync(Guid employeeId)
        {
            var data = await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }



        public async Task<List<EmployeeCombinedDetailDto>> GetEmployeeTempDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeTempDetailsByIdAsync(employeeId);
            return data;
        }

        //bank detail-
        public async Task<Guid> SaveBankDetailAsync(EmployeeBankDetaelDto bankDetailDto, string submittedBy)
        {
            if (bankDetailDto == null)
                throw new ArgumentNullException(nameof(bankDetailDto));

            var result = await _attendence.SaveBankDetailTempAsync(bankDetailDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(bankDetailDto.EmployeeId);
            return result;
        }


        public async Task<bool> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateBankDetailTempByEmployeeIdAsync(employeeId, bankDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }
        public async Task<List<EmployeeBankDetaelDto>> GetEmployeebankDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeebankDetailsByIdAsync(employeeId);
            return data;
        }



        //Education detail--
        public async Task<Guid> SaveeducationDetailTempAsync(EmployeeEducationDetailsDto educationDetailDto, string submittedBy)
        {
            var data = await _attendence.SaveeducationDetailTempAsync(educationDetailDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(educationDetailDto.EmployeeId ?? Guid.Empty);
            return data;
        }

        public async Task<bool> UpdateEducationDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeEducationDetailsDto educationDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateEducationDetailTempByEmployeeIdAsync(employeeId, educationDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<List<EmployeeEducationDetailsDto>> GetEmployeeeducationDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeEducationDetailsByIdAsync(employeeId);
            return data;
        }


        public async Task<Guid> SaveStatutoriesTempAsync(EmployeeStatutoriesIdentityNoDto StatutoriesDto, string submittedBy)
        {
            var data = await _attendence.SaveStatutoriesTempAsync(StatutoriesDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(StatutoriesDto.EmployeeId);
            return data;
        }


        public async Task<bool> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, EmployeeStatutoriesIdentityNoDto statutoriesDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateStatutoriesTempByEmployeeIdAsync(employeeId, statutoriesDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }



        public async Task<List<EmployeeStatutoriesIdentityNoDto>> GetEmployeeStatutoriesByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeStatutoriesByIdAsync(employeeId);
            return data;
        }

        //familydetail--

        public async Task<Guid> SaveemployeefamilydetailsTempAsync(EmployeeFamilyDetailsDto familyDto, string submittedBy)
        {
            var data = await _attendence.SaveemployeefamilydetailsTempAsync(familyDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(familyDto.EmployeeId);
            return data;
        }

        public async Task<bool> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, EmployeeFamilyDetailsDto familyDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatefamilyTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<Guid> SaveemployeenomineedetailsTempAsync(EmployeeNomineesDto nomineeDto, string submittedBy)
        {
            var result = await _attendence.SaveemployeenomineedetailsTempAsync(nomineeDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(nomineeDto.EmployeeId);
            return result;
        }

        public async Task<List<EmployeeNomineesDto>> GetEmployeeNomineesByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeNomineesByIdAsync(employeeId);
            return data;
        }

        public async Task<List<EmployeeFamilyDetailsDto>> GetEmployeeFamilyDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeFamilyDetailsByIdAsync(employeeId);
            return data;
        }


        public async Task<Guid> SavePfPreviousEmployeeDetailsTempAsync(PfPreviousEmployeeDetailsDto previousDto, string submittedBy)
        {
            var data = await _attendence.SavePfPreviousEmployeeDetailsTempAsync(previousDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(previousDto.EmployeeId);
            return data;
        }





        public async Task<bool> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, EmployeeMedicalDetailDto medicaldto, string modifiedby)
        {
            var data = await _attendence.UpdateEmployeeMedicalDetailsByEmployeeIdAsync(employeeId, medicaldto, modifiedby);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }
        public async Task<List<PfPreviousEmployeeDetailsDto>> GetPfPreviousEmployeeDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetPfPreviousEmployeeDetailsByIdAsync(employeeId);
            return data;
        }


        public async Task<Guid> SaveEmployeeMedicalDetailsTempAsync(EmployeeMedicalDetailDto previousDto, string submittedBy)
        {
            var data = await _attendence.SaveEmployeeMedicalDetailsTempAsync(previousDto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(previousDto.EmployeeId);
            return data;
        }


        public async Task<bool> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, PfPreviousEmployeeDetailsDto previousDto, string modifiedBy)
        {
            var data = await _attendence.UpdatepfpreviousTempByEmployeeIdAsync(employeeId, previousDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            return data;
        }

        public async Task<List<EmployeeMedicalDetailDto>> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetEmployeeMedicalDetailsByIdAsync(employeeId);
            return data;
        }


        public async Task<Guid> SaveEmployeeDecelarationTempAsync(DeclarationAndAgreementDto Dto, string submittedBy)
        {
            var data = await _attendence.SaveEmployeeDecelarationTempAsync(Dto, submittedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(Dto.EmployeeId);
            await _attendence.GetEmployeeFormStatusesAsync(Dto.EmployeeId);
            return data;
        }


        public async Task<bool> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, DeclarationAndAgreementDto declarationDto, string modifiedBy)
        {
            var data = await _attendence.UpdateEmployeeDecelarationByEmployeeIdAsync(employeeId, declarationDto, modifiedBy);
            await _attendence.UpdateOnboardingStatusFromTempBatchesAsync(employeeId);
            await _attendence.GetEmployeeFormStatusesAsync(employeeId);
            return data;
        }
        public async Task<List<DeclarationAndAgreementDto>> GetDeclarationAndAgreementByIdAsync(Guid employeeId)
        {
            var data = await _attendence.GetDeclarationAndAgreementByIdAsync(employeeId);
            return data;
        }




        public async Task ApproveEmployeeDataAsync(Guid employeeId, string approvedBy)
        {
            await _attendence.ApproveEmployeeDataAsync(employeeId, approvedBy);
        }




        public async Task ApproveEmployeeFamilyContacts(Guid employeeFamilyId, string? approvedBy)
        {
            await _attendence.ApproveEmployeeFamilyContacts(employeeFamilyId, approvedBy);
        }



        public async Task ApproveEmployeepersonalDataAsync(ApproveEmployeeRequestDto request, string approvedBy)
        {
            await _attendence.ApproveEmployeeDataAsync(request, approvedBy);
        }






        public async Task ApproveEmployeeDataAsync(ApproveEmployeeRequestDto request, string approvedBy)
        {
            await _attendence.ApproveEmployeeDataAsync(request, approvedBy);
        }




        public async Task<DashboardSummaryDto> GetDashboardSummaryDistinctAsync()
        {
            var data = await _attendence.GetDashboardSummaryDistinctAsync();
            return data;

        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryFromOnBoardStatusesAsync()
        {
            var data = await _attendence.GetDashboardSummaryFromOnBoardStatusesAsync();
            return data;
        }

        public async Task<DashboardSummaryDto> GetHRDashboardSummaryFromOnBoardStatusesAsync()
        {
            var data = await _attendence.GetHRDashboardSummaryFromOnBoardStatusesAsync();
            return data;
        }





        public async Task<List<object>> GetEmployeesByStatusAsync(string status)
        {
            var data = await _attendence.GetEmployeesByStatusAsync(status);
            return data;
        }

        public async Task<object> GetEmployeeRecordsAsync(string status, Guid employeeId)
        {
            var data = await _attendence.GetEmployeeRecordsAsync(status, employeeId);
            return data;
        }



        public async Task<List<HrRegisterEmployeeDto>> RegisterByHrBulkAsync(List<HrRegisterEmployeeDto> models)
        {
            if (models == null || !models.Any())
                throw new ArgumentException("Employee list is empty.");

            var emails = models.Select(m => m.Email.ToLower()).ToList();
            var existingUsers = await _attendence.GetExistingEmailsAsync(emails);

            var newEmployeesList = models
                .Where(m => !existingUsers.Contains(m.Email.ToLower()))
                .Select(m =>
                {
                    var employee = new Employee
                    {
                        FirstName = m.FirstName,
                        Email = m.Email,
                        NormalizedEmail = m.Email.ToUpper(),
                        PhoneNumber = m.PhoneNumber,
                        TenantSchema = "default",
                        UserName = m.Email,
                        NormalizedUserName = m.Email.ToUpper()
                    };

                    var passwordHasher = new PasswordHasher<Employee>();
                    employee.PasswordHash = passwordHasher.HashPassword(employee, m.Password ?? "Nemo@123");

                    return employee;
                }).ToList();

            if (newEmployeesList.Any())
            {
                await _attendence.BulkInsertEmployeesAsync(newEmployeesList);

                var mailTasks = newEmployeesList.Select(emp =>
                {
                    string verificationLink = "https://fovestta.com/dist/#/onboarding/Employee-Onboarding";
                    return _otpService.SendEmailLinkAsync(emp.Email, emp.FirstName, verificationLink);
                });

                await Task.WhenAll(mailTasks);
            }


            return newEmployeesList.Select(e => new HrRegisterEmployeeDto
            {
                FirstName = e.FirstName,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber
            }).ToList();
        }



        public async Task<List<EmployeeFormStatus>> GetEmployeeFormStatusesAsync(Guid employeeId)
        {
            return await _attendence.GetEmployeeFormStatusesAsync(employeeId);
        }



        public async Task<HRReview> SaveHRReviewAsync(Guid employeeId, string status, string remark = null)
        {
            return await _attendence.SaveHRReviewAsync(employeeId, status, remark);

        }

        public async Task<HRReview> GetHRReviewAsync(Guid employeeId)
        {
            return await _attendence.GetHRReviewAsync(employeeId);
        }



        public async Task<List<SD.Nemo.DAL.Models.HRReviewListDto>> GetHRReview(string status)
        {
            return await _attendence.GetHRReview(status);
        }



        public async Task<List<EmployeeOnBoardDto>> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null)
        {
            var data = await _attendence.GetEmployeeOnBoardListAsync(byEmployeeId);
            return data;
        }





        public async Task<BranchLeaveEncashmentSettingsDto> AddAsync(BranchLeaveEncashmentSettingsDto dto)
        {
            var entity = new BranchLeaveEncashmentSetting
            {
                CompanyBranchId = dto.CompanyBranchId,
                MaxEncashmentDays = dto.MaxEncashmentDays,
                MinLeaveBalance = dto.MinLeaveBalance,
                TaxExemptionLimit = dto.TaxExemptionLimit,
                TDSRate = dto.TDSRate,
                Remark = dto.Remark,
                Status = dto.Status
            };

            var result = await _attendence.AddAsync(entity);

            return new BranchLeaveEncashmentSettingsDto
            {
                CompanyBranchId = result.CompanyBranchId,
                MaxEncashmentDays = result.MaxEncashmentDays,
                MinLeaveBalance = result.MinLeaveBalance,
                TaxExemptionLimit = result.TaxExemptionLimit,
                TDSRate = result.TDSRate,
                Remark = result.Remark,
                Status = result.Status
            };
        }




        public async Task<BranchLeaveEncashmentSettingDto> UpdateAsync(BranchLeaveEncashmentSettingDto dto)
        {
            if (!dto.BranchLeaveId.HasValue || dto.BranchLeaveId == Guid.Empty)
                throw new Exception("Invalid Id for update.");

            var entity = new BranchLeaveEncashmentSetting
            {
                BranchLeaveId = dto.BranchLeaveId.Value,
                CompanyBranchId = dto.CompanyBranchId,
                MaxEncashmentDays = dto.MaxEncashmentDays,
                MinLeaveBalance = dto.MinLeaveBalance,
                TaxExemptionLimit = dto.TaxExemptionLimit,
                TDSRate = dto.TDSRate,
                Remark = dto.Remark,
                Status = dto.Status
            };

            var result = await _attendence.UpdateAsync(entity);

            return new BranchLeaveEncashmentSettingDto
            {
                BranchLeaveId = result.BranchLeaveId,
                CompanyBranchId = result.CompanyBranchId,
                MaxEncashmentDays = result.MaxEncashmentDays,
                MinLeaveBalance = result.MinLeaveBalance,
                TaxExemptionLimit = result.TaxExemptionLimit,
                TDSRate = result.TDSRate,
                Remark = result.Remark,
                Status = result.Status
            };
        }


        public async Task DeleteAsync(Guid BranchLeaveId)
        {
            await _attendence.DeleteAsync(BranchLeaveId);
        }


        public async Task<List<BranchLeaveEncashmentSettingDto>> GetAllAsync()
        {
            var list = await _attendence.GetAllAsync();
            return list.Select(x => new BranchLeaveEncashmentSettingDto
            {
                BranchLeaveId = x.BranchLeaveId,
                CompanyBranchId = x.CompanyBranchId,
                MaxEncashmentDays = x.MaxEncashmentDays,
                MinLeaveBalance = x.MinLeaveBalance,
                TaxExemptionLimit = x.TaxExemptionLimit,
                TDSRate = x.TDSRate,
                Remark = x.Remark,
                Status = x.Status
            }).ToList();
        }


        public async Task<BranchLeaveEncashmentSettingDto> GetByIdAsync(Guid BranchLeaveId)
        {
            var x = await _attendence.GetByIdAsync(BranchLeaveId);
            if (x == null) return null;

            return new BranchLeaveEncashmentSettingDto
            {
                BranchLeaveId = x.BranchLeaveId,
                CompanyBranchId = x.CompanyBranchId,
                MaxEncashmentDays = x.MaxEncashmentDays,
                MinLeaveBalance = x.MinLeaveBalance,
                TaxExemptionLimit = x.TaxExemptionLimit,
                TDSRate = x.TDSRate,
                Remark = x.Remark,
                Status = x.Status
            };
        }




        public async Task<AddLeaveYearDto> AddLeaveYearAsync(AddLeaveYearDto dto)
        {
            var entity = new LeaveYear
            {
                LeaveYearId = Guid.NewGuid(),
                LeaveYearName = dto.LeaveYearName,
                LeaveyearStartDate = dto.LeaveyearStartDate,
                LeaveyearEndDate = dto.LeaveyearEndDate,
                Status = dto.Status,
                CompanyId = dto.CompanyId
            };

            var result = await _attendence.AddleaveyearAsync(entity);

            return new AddLeaveYearDto
            {
                LeaveYearName = entity.LeaveYearName,
                LeaveyearStartDate = entity.LeaveyearStartDate,
                LeaveyearEndDate = entity.LeaveyearEndDate,
                Status = entity.Status,
                CompanyId = entity.CompanyId
            };
        }
        public async Task<LeaveYearDto> UpdateleaveyearAsync(LeaveYearDto dto)
        {
            if (!dto.LeaveYearId.HasValue || dto.LeaveYearId == Guid.Empty)
                throw new Exception("Invalid Id for update.");

            var entity = new LeaveYear
            {
                LeaveYearId = dto.LeaveYearId.Value,
                LeaveYearName = dto.LeaveYearName,
                LeaveyearStartDate = dto.LeaveyearStartDate,
                LeaveyearEndDate = dto.LeaveyearEndDate,
                CompanyId = dto.CompanyId,
                Status = dto.Status
            };

            var result = await _attendence.UpdateleaveyearAsync(entity);

            return new LeaveYearDto
            {
                LeaveYearId = dto.LeaveYearId.Value,
                LeaveYearName = dto.LeaveYearName,
                LeaveyearStartDate = dto.LeaveyearStartDate,
                LeaveyearEndDate = dto.LeaveyearEndDate,
                CompanyId = dto.CompanyId,
                Status = dto.Status
            };
        }



        public async Task<bool> DeleteleaveyearAsync(Guid LeaveYearId)
        {
            return await _attendence.DeleteleaveyearAsync(LeaveYearId);
        }

        public async Task<LeaveYearDto?> GetleaveyearByIdAsync(Guid leaveYearId)
        {
            var result = await _attendence.GetleaveyearByIdAsync(leaveYearId);
            if (result == null) return null;

            return new LeaveYearDto
            {
                LeaveYearId = result.LeaveYearId,
                LeaveYearName = result.LeaveYearName,
                LeaveyearStartDate = result.LeaveyearStartDate,
                LeaveyearEndDate = result.LeaveyearEndDate,
                Status = result.Status,
                CompanyId = result.CompanyId
            };
        }

        public async Task<List<LeaveYearDto>> GetLeaveYearAllAsync()
        {
            var result = await _attendence.GetleaveenyearAllAsync();
            return result.Select(x => new LeaveYearDto
            {
                LeaveYearId = x.LeaveYearId,
                LeaveYearName = x.LeaveYearName,
                LeaveyearStartDate = x.LeaveyearStartDate,
                LeaveyearEndDate = x.LeaveyearEndDate,
                Status = x.Status,
                CompanyId = x.CompanyId
            }).ToList();
        }




        public async Task<EmployeeLeaveEncashmentDto> AddleaveEncashmentAsync(EmployeeLeaveEncashmentDto dto)
        {
            var entity = new EmployeeLeaveEncashment
            {
                EmployeeId = dto.EmployeeId,
                LeaveYearId = dto.LeaveYearId,
                ApplicationDate = dto.ApplicationDate,
                LeavetypeId = dto.LeavetypeId,
                NoOfDaysToEncash = dto.NoOfDaysToEncash,
                Reason = dto.Reason,
                Basic = dto.Basic,
                DA = dto.DA,
                NetAmount = dto.NetAmount,
                Status = dto.Status
            };

            var result = await _attendence.AddleaveEncashmentAsync(entity);

            return new EmployeeLeaveEncashmentDto
            {
                EmployeeLeaveEncashmentId = result.EmployeeLeaveEncashmentId,
                EmployeeId = result.EmployeeId,
                LeaveYearId = result.LeaveYearId,
                ApplicationDate = result.ApplicationDate,
                LeavetypeId = result.LeavetypeId,
                NoOfDaysToEncash = result.NoOfDaysToEncash,
                Reason = result.Reason,
                Basic = result.Basic,
                DA = result.DA,
                NetAmount = result.NetAmount,
                Status = result.Status
            };
        }

        public async Task<EmployeeLeaveEncashmentDto> UpdateleaveencashmentAsync(EmployeeLeaveEncashmentDto dto)
        {
            if (!dto.EmployeeLeaveEncashmentId.HasValue || dto.EmployeeLeaveEncashmentId == Guid.Empty)
                throw new Exception("Invalid Id for update.");

            var entity = new EmployeeLeaveEncashment
            {
                EmployeeLeaveEncashmentId = dto.EmployeeLeaveEncashmentId.Value,
                EmployeeId = dto.EmployeeId,
                LeaveYearId = dto.LeaveYearId,
                ApplicationDate = dto.ApplicationDate,
                LeavetypeId = dto.LeavetypeId,
                NoOfDaysToEncash = dto.NoOfDaysToEncash,
                Reason = dto.Reason,
                Basic = dto.Basic,
                DA = dto.DA,
                NetAmount = dto.NetAmount,
                Status = dto.Status
            };

            var result = await _attendence.UpdateleaveencashmentAsync(entity);

            return new EmployeeLeaveEncashmentDto
            {
                EmployeeLeaveEncashmentId = result.EmployeeLeaveEncashmentId,
                EmployeeId = result.EmployeeId,
                LeaveYearId = result.LeaveYearId,
                ApplicationDate = result.ApplicationDate,
                LeavetypeId = result.LeavetypeId,
                NoOfDaysToEncash = result.NoOfDaysToEncash,
                Reason = result.Reason,
                Basic = result.Basic,
                DA = result.DA,
                NetAmount = result.NetAmount,
                Status = result.Status
            };
        }

        public async Task<bool> DeleteleaveencashmentAsync(Guid EmployeeLeaveEncashmentId)
        {
            return await _attendence.DeleteleaveencashmentAsync(EmployeeLeaveEncashmentId);
        }

        public async Task<EmployeeLeaveEncashmentDto?> GetleaveencashmentByIdAsync(Guid EmployeeLeaveEncashmentId)
        {
            var result = await _attendence.GetleaveencashmentByIdAsync(EmployeeLeaveEncashmentId);
            if (result == null) return null;

            return new EmployeeLeaveEncashmentDto
            {
                EmployeeLeaveEncashmentId = result.EmployeeLeaveEncashmentId,
                EmployeeId = result.EmployeeId,
                LeaveYearId = result.LeaveYearId,
                ApplicationDate = result.ApplicationDate,
                LeavetypeId = result.LeavetypeId,
                NoOfDaysToEncash = result.NoOfDaysToEncash,
                Reason = result.Reason,
                Basic = result.Basic,
                DA = result.DA,
                NetAmount = result.NetAmount,
                Status = result.Status
            };
        }

        public async Task<List<EmployeeLeaveEncashmentDto>> GetleaveencashmentAllAsync()
        {
            var result = await _attendence.GetleaveencashmentAllAsync();
            return result.Select(e => new EmployeeLeaveEncashmentDto
            {
                EmployeeLeaveEncashmentId = e.EmployeeLeaveEncashmentId,
                EmployeeId = e.EmployeeId,
                LeaveYearId = e.LeaveYearId,
                ApplicationDate = e.ApplicationDate,
                LeavetypeId = e.LeavetypeId,
                NoOfDaysToEncash = e.NoOfDaysToEncash,
                Reason = e.Reason,
                Basic = e.Basic,
                DA = e.DA,
                NetAmount = e.NetAmount,
                Status = e.Status
            }).ToList();
        }


        public async Task<List<Leavemasterdto>> GetActiveEncashableLeaveTypesAsync()
        {
            var result = await _attendence.GetActiveEncashableLeaveTypesAsync();

            return result.Select(l => new Leavemasterdto
            {
                LeaveTypeMasterId = l.LeaveTypeMasterId,
                LeaveTypeName = l.LeaveTypeName,
                BranchId = l.CompanyBranchId ?? Guid.Empty,
                Description = l.Description,
               // PaidLeave = (int)l.PaidLeave,
                Carryforward = l.Carryforward,
                Encashable = l.Encashable,
                Status = l.Status
            }).ToList();
        }


        public async Task<List<LeavemasterWithBalanceDto>> GetActiveEncashableLeaveTypesWithBalanceAsync(Guid employeeId)
        {
            var leaveTypes = await _attendence.GetActiveEncashableLeaveTypesAsync();

            var leaveBalances = await _attendence.GetAllLeavedetailsbyEmployeeid(employeeId);

            var balanceDict = leaveBalances
                .Where(b => b.LeaveTypeMasterId != null)
                .ToDictionary(b => b.LeaveTypeMasterId.Value, b => b);

            var result = leaveTypes.Select(l =>
            {

                balanceDict.TryGetValue(l.LeaveTypeMasterId, out var balance);

                return new LeavemasterWithBalanceDto
                {
                    LeaveTypeMasterId = l.LeaveTypeMasterId,
                    EmployeeId = employeeId,
                    LeaveTypeName = l.LeaveTypeName,
                    BranchId = l.CompanyBranchId ?? Guid.Empty,
                    Description = l.Description,
                   // PaidLeave = (int)l.PaidLeave,
                    Carryforward = l.Carryforward,
                    Encashable = l.Encashable,
                    Status = l.Status,

                    TotalEntitlement = balance?.TotalEntitlement ?? 0,
                    TotalAccumulated = balance?.TotalEcumulated ?? 0,
                    Availed = balance?.Availed ?? 0,
                    TotalAvailable = balance?.TotalAvailable ?? 0,
                    TotalApplied = balance?.TotalApplied ?? 0
                };
            }).ToList();

            return result;
        }


        public async Task<List<EmployeeLeavemaxandminEncashmentDto>> PrepareLeaveEncashment(Guid employeeId, Guid branchId)
        {
            var data = await _attendence.PrepareLeaveEncashment(employeeId, branchId);

            var result = data.Select(x => new EmployeeLeavemaxandminEncashmentDto
            {
                EmployeeId = x.EmployeeId,
                LeaveTypeMasterId = x.LeaveTypeMasterId,
                NoOfDaysToEncash = x.NoOfDaysToEncash,
                MaxEncashmentDays = x.MaxEncashmentDays,
                MinLeaveBalance = x.MinLeaveBalance,
                TaxExemptionLimit = x.TaxExemptionLimit,
                TDSRate = x.TDSRate,
                ApplicationDate = x.ApplicationDate,
                Status = x.Status
            }).ToList();

            return result;
        }




        // Manager approvel


        //public async Task<EmployeeLeaveEncashmentDtos> ApproveLeaveEncashmentAsync( Guid encashmentId, Guid managerId, Guid utilityFinancialYearId,Guid payHeadId)
        //{
        //    var encashment = await _attendence.GetleaveencashmentByIdAsync(encashmentId);
        //    if (encashment == null)
        //        throw new Exception("Record not found");

        //    if (!DateTime.TryParse(encashment.ApplicationDate, out var appDate))
        //        throw new Exception("Invalid ApplicationDate format");

        //    int monthNumber = appDate.Month;

        //    encashment.Status = "Approved";
        //    encashment.EmployeeBasicDetail.ManagerId = managerId;
        //    await _attendence.UpdateleaveencashmentAsync(encashment);

        //    var annualComponent = new AnnualComponents
        //    {
        //        AnnualComponentsId = Guid.NewGuid(),
        //        EmployeeId = encashment.EmployeeId.Value,
        //        Month = monthNumber,
        //        Statust = encashment.Status,
        //        CreatedDate = DateTime.UtcNow,
        //        CreatedBy = managerId.ToString(),
        //        UtilityFinancialYearId = utilityFinancialYearId,
        //        PayHeadId = payHeadId,
        //        CompanyBranchId = encashment.EmployeeBasicDetail.CompanyBranchId,
        //        Amount = encashment.NetAmount
        //    };

        //    await _attendence.AddAnnualComponentAsync(annualComponent);

        //    return new EmployeeLeaveEncashmentDtos
        //    {
        //        EmployeeLeaveEncashmentId = encashment.EmployeeLeaveEncashmentId,
        //        EmployeeId = encashment.EmployeeId.Value,
        //        LeaveYearId = encashment.LeaveYearId
        //        .Value,
        //        ApplicationDate = encashment.ApplicationDate,
        //        LeavetypeId = encashment.LeavetypeId.Value,
        //        NoOfDaysToEncash = encashment.NoOfDaysToEncash.Value,
        //        Reason = encashment.Reason,
        //        Basic = encashment.Basic.Value,
        //        DA = encashment.DA.Value,
        //        NetAmount = encashment.NetAmount.Value,
        //        Status = encashment.Status,
        //        ApprovedBy = managerId.ToString()
        //    };
        //}


        public async Task<EmployeeLeaveEncashmentDtos> ApproveLeaveEncashmentAsync(Guid encashmentId, Guid managerId, Guid utilityFinancialYearId, Guid payHeadId, string actionType)
        {
            var encashment = await _attendence.GetleaveencashmentByIdAsync(encashmentId);
            if (encashment == null)
                throw new Exception("Record not found");

            if (!DateTime.TryParse(encashment.ApplicationDate, out var appDate))
                throw new Exception("Invalid ApplicationDate format");

            int monthNumber = appDate.Month;

            if (actionType.Equals("Approve", StringComparison.OrdinalIgnoreCase))
            {
                encashment.Status = "Approved";
            }
            else if (actionType.Equals("Reject", StringComparison.OrdinalIgnoreCase))
            {
                encashment.Status = "Rejected";
            }
            else
            {
                throw new Exception("Invalid action type. Allowed: Approve / Reject");
            }

            encashment.EmployeeBasicDetail.ManagerId = managerId;
            await _attendence.UpdateleaveencashmentAsync(encashment);

            if (encashment.Status == "Approved")
            {
                var annualComponent = new AnnualComponents
                {
                    AnnualComponentsId = Guid.NewGuid(),
                    EmployeeId = encashment.EmployeeId.Value,
                    Month = monthNumber,
                    Statust = encashment.Status,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = managerId.ToString(),
                    UtilityFinancialYearId = utilityFinancialYearId,
                    PayHeadId = payHeadId,
                    CompanyBranchId = encashment.EmployeeBasicDetail.CompanyBranchId,
                    Amount = encashment.NetAmount
                };

                await _attendence.AddAnnualComponentAsync(annualComponent);

                var leaveDetail = await _attendence.GetEmployeeLeaveDetailByIdAsync(
                    encashment.EmployeeId.Value,
                    encashment.LeavetypeId.Value);

                if (leaveDetail != null)
                {
                    leaveDetail.TotalAvailable = (leaveDetail.TotalAvailable ?? 0) - (encashment.NoOfDaysToEncash ?? 0);

                    if (leaveDetail.TotalAvailable < 0)
                        leaveDetail.TotalAvailable = 0;

                    await _attendence.UpdateEmployeeLeaveDetailsAsync(leaveDetail);
                }
            }

            return new EmployeeLeaveEncashmentDtos
            {
                EmployeeLeaveEncashmentId = encashment.EmployeeLeaveEncashmentId,
                EmployeeId = encashment.EmployeeId.Value,
                LeaveYearId = encashment.LeaveYearId.Value,
                ApplicationDate = encashment.ApplicationDate,
                LeavetypeId = encashment.LeavetypeId.Value,
                NoOfDaysToEncash = encashment.NoOfDaysToEncash.Value,
                Reason = encashment.Reason,
                Basic = encashment.Basic.Value,
                DA = encashment.DA.Value,
                NetAmount = encashment.NetAmount.Value,
                Status = encashment.Status,
                ApprovedBy = managerId.ToString()
            };
        }



        public async Task<List<EmployeeLeaveEncashmentDtos>> GetLeaveEncashmentByManagerIdAsync(Guid managerId)
        {
            var encashments = await _attendence.GetLeaveEncashmentByManagerIdAsync(managerId);

            return encashments.Select(e => new EmployeeLeaveEncashmentDtos
            {
                EmployeeLeaveEncashmentId = e.EmployeeLeaveEncashmentId,
                EmployeeId = e.EmployeeId.Value,
                LeaveYearId = e.LeaveYearId.Value,
                ApplicationDate = e.ApplicationDate,
                LeavetypeId = e.LeavetypeId.Value,
                NoOfDaysToEncash = e.NoOfDaysToEncash.Value,
                Reason = e.Reason,
                Basic = e.Basic.Value,
                DA = e.DA.Value,
                NetAmount = e.NetAmount.Value,
                Status = e.Status,
                ApprovedBy = e.EmployeeBasicDetail.ManagerId.ToString()
            }).ToList();
        }


        public async Task<List<ManagerleaveEncashment>> GetAllLeaveEncashmentDashboardAsync()
        {
            var encashments = await _attendence.GetAlllleaveencashmentDashboard();

            var result = encashments.Select(e => new ManagerleaveEncashment
            {
                EmployeeLeaveEncashmentId = e.EmployeeLeaveEncashmentId,

                EmployeeId = e.EmployeeId ?? Guid.Empty,
                EmployeefirstName = e.EmployeeBasicDetail != null
                    ? $"{e.EmployeeBasicDetail.EmployeeFirstName} {e.EmployeeBasicDetail.EmployeeLastName}"
                    : null,

                LeaveYearId = e.LeaveYearId ?? Guid.Empty,
                LeaveYearName = e.LeaveYear?.LeaveYearName,

                LeavetypeId = e.LeavetypeId ?? Guid.Empty,
                LeaveTypeName = e.LeaveType?.LeaveTypeName,

                ApplicationDate = e.ApplicationDate,
                NoOfDaysToEncash = e.NoOfDaysToEncash ?? 0,
                Reason = e.Reason,
                Basic = e.Basic ?? 0,
                DA = e.DA ?? 0,
                NetAmount = e.NetAmount ?? 0,
                Status = e.Status,

                ManagerId = e.EmployeeBasicDetail?.ManagerId,
                ManagerName = e.EmployeeBasicDetail?.Manager != null
                    ? $"{e.EmployeeBasicDetail.Manager.EmployeeFirstName} {e.EmployeeBasicDetail.Manager.EmployeeLastName}"
                    : null,

                ApprovedBy = e.EmployeeBasicDetail?.ManagerId,
                ApprovedByName = e.EmployeeBasicDetail?.Manager != null
                    ? $"{e.EmployeeBasicDetail.Manager.EmployeeFirstName} {e.EmployeeBasicDetail.Manager.EmployeeFirstName}"
                    : null
            }).ToList();

            return result;
        }


        public async Task ArchiveOldMovementAsync()
        {
            try
            {
                string tableName = "EmployeeMovements";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldMovements = await _attendence.GetOldEmployeeMovementAsync(cutoffDate);
                if (!oldMovements.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldMovements.Select(x => new Hist_Employeemovement
                {
                    MovementID = x.MovementID,
                    EmployeeAttendanceSouceId = x.EmployeeAttendanceSouceId,
                    MovementType = x.MovementType,
                    MovementTimeUnix = x.MovementTimeUnix,
                  //  LateIn = x.LateIn,
                   // EarlyOut = x.EarlyOut,
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _attendence.AddHistoryRecordsAsync(historyData);

                _attendence.RemoveOldmovement(oldMovements);

                await _attendence.SaveChangesAsync();

                Console.WriteLine($"{historyData.Count} EmployeeMovement records archived successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old employee movements.", ex);
            }
        }


    }

}






