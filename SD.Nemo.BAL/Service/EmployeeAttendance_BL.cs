using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
   
{
    public class EmployeeAttendance_BL : IEmployeeAttendance_BL
    {
        private readonly IEmployeeAttendance_DL _EmployeeAttendance_DL;
        private readonly IMapper _mapper;
        private readonly IEmployeeService_DL _employeeService_DL  ;

        public EmployeeAttendance_BL(IEmployeeAttendance_DL EmployeeAttendance_DL, IMapper mapper , IEmployeeService_DL employeeService_DL)
        {
            _EmployeeAttendance_DL = EmployeeAttendance_DL;
            _mapper = mapper;
            _employeeService_DL = employeeService_DL;
        }


      


        public async Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceListDto obj_EmployeeAttendanceListDto)
        {
            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto
            {
                IsSuccessfulEmployeeAttendenceDetail = false,
                Errors = new List<string>()
            };

            if (obj_EmployeeAttendanceListDto.employeeAttendanceDtos == null || !obj_EmployeeAttendanceListDto.employeeAttendanceDtos.Any())
            {
                employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
                return employeeAttendanceResponseDto;
            }

            var employeeAttendanceList = _mapper.Map<List<EmployeeAttendance>>(obj_EmployeeAttendanceListDto.employeeAttendanceDtos);
            var employeeIds = employeeAttendanceList.Select(x => x.EmployeeId).Distinct().ToList();
            
            // Assuming all attendances in the batch are for the same month/year as per common use case
            // If they are mixed, we can still optimize by fetching all existing ones.
            var firstEntry = employeeAttendanceList.First();
            var month = firstEntry.AttendanceMonth;
            var year = firstEntry.AttendanceYear;

            var existingAttendances = await _EmployeeAttendance_DL.GetEmployeeAttendancesAsync(employeeIds, month, year);

            if (existingAttendances.Any())
            {
                _EmployeeAttendance_DL.RemoveEmployeeAttendances(existingAttendances);
            }

            await _EmployeeAttendance_DL.AddEmployeeAttendancesAsync(employeeAttendanceList);
            await _EmployeeAttendance_DL.SaveChangesAsync();

            employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            return employeeAttendanceResponseDto;
        }





        public async Task<tblLeaveApplyResponseDto> CreateDynamicLeaveApply(EmployeeAttendanceListDto obj_EmployeeAttendanceListDto)
        {
            tblLeaveApplyResponseDto responseDto = new tblLeaveApplyResponseDto
            {
                IsSuccessfulLeaveApply = false,
                Errors = new List<string>()
            };

            if (obj_EmployeeAttendanceListDto.employeeAttendanceDtos == null || !obj_EmployeeAttendanceListDto.employeeAttendanceDtos.Any())
            {
                responseDto.IsSuccessfulLeaveApply = true;
                return responseDto;
            }

            var leaveTypesMasterAll = await _EmployeeAttendance_DL.GetAllLeaveTypes();
            var leaveTypesMaster = leaveTypesMasterAll
                .GroupBy(lt => lt.LeaveTypeName, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
            var employeeAttendanceList = _mapper.Map<List<EmployeeAttendance>>(obj_EmployeeAttendanceListDto.employeeAttendanceDtos);
            var employeeIds = employeeAttendanceList.Select(x => x.EmployeeId).Distinct().ToList();

            var firstEntry = obj_EmployeeAttendanceListDto.employeeAttendanceDtos.First();
            int month = int.Parse(firstEntry.AttendanceMonth);
            int year = int.Parse(firstEntry.AttendanceYear);

            // Prefetch existing data
            var existingAttendances = await _EmployeeAttendance_DL.GetEmployeeAttendancesAsync(employeeIds, firstEntry.AttendanceMonth, firstEntry.AttendanceYear);
            var existingLeaves = await _EmployeeAttendance_DL.GetLeaveAppliesByEmployeeIdsAndDatesAsync(employeeIds, month, year);

            // Delete existing
            if (existingAttendances.Any())
            {
                _EmployeeAttendance_DL.RemoveEmployeeAttendances(existingAttendances);
            }
            if (existingLeaves.Any())
            {
                await _EmployeeAttendance_DL.RemoveLeaveAppliesAsync(existingLeaves);
            }

            var newLeaveApplies = new List<LeaveApply>();

            foreach (var dto in obj_EmployeeAttendanceListDto.employeeAttendanceDtos)
            {
                foreach (var leaveType in leaveTypesMaster)
                {
                    if (!dto.LeaveTypes.ContainsKey(leaveType.LeaveTypeName))
                        continue;

                    int leaveDays = Convert.ToInt32(dto.LeaveTypes[leaveType.LeaveTypeName]);
                    if (leaveDays <= 0) continue;

                    newLeaveApplies.Add(new LeaveApply
                    {
                        EmployeeId = dto.EmployeeId,
                        Startdate = new DateTime(year, month, 1),
                        Enddate = new DateTime(year, month, Math.Min(leaveDays, DateTime.DaysInMonth(year, month))),
                        RequestStatus = "Approved",
                        Description = $"{leaveType.LeaveTypeName} - {leaveDays} day(s)",
                        LeaveTypeMasterId = leaveType.LeaveTypeMasterId
                    });
                }
            }

            await _EmployeeAttendance_DL.AddEmployeeAttendancesAsync(employeeAttendanceList);
            await _EmployeeAttendance_DL.AddLeaveAppliesAsync(newLeaveApplies);
            await _EmployeeAttendance_DL.SaveChangesAsync();

            responseDto.IsSuccessfulLeaveApply = true;
            return responseDto;
        }


        public List<EmployeeAttendanceFieldDto> EmployeeAttendanceListByMonth(string Month)
        {
            List<EmployeeAttendance> Employeefromdb = _EmployeeAttendance_DL.EmployeeAttendanceListByMonth(Month);
            List<EmployeeAttendanceFieldDto> employeeAttendanceFieldDtos = _mapper.Map<List<EmployeeAttendanceFieldDto>>(Employeefromdb);
            return employeeAttendanceFieldDtos;
        }

        public async Task<EmployeeAttendanceFieldDto> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
        {
            var Employeerequest = await _EmployeeAttendance_DL.EmployeeAttendanceById(guidEmployeeAttendanceId);
            EmployeeAttendanceFieldDto employeeAttendanceFieldDto = _mapper.Map<EmployeeAttendanceFieldDto>(Employeerequest);
            return employeeAttendanceFieldDto;
        }


        public async Task<EmployeeAttendanceResponseDto> EmployeeAttendanceUpdate(EmployeeAttendanceListDto employeeAttendanceListDto)
        {
            var employeeAttendanceDtosList = _mapper.Map<List<EmployeeAttendance>>(employeeAttendanceListDto.employeeAttendanceDtos);

          

            var resultesemployeeAttendanceDtosList = await _EmployeeAttendance_DL.EmployeeAttendanceUpdate(employeeAttendanceDtosList);


            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto();
            if (resultesemployeeAttendanceDtosList != null )
            {
                employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            }
            else
            {
                employeeAttendanceResponseDto.Errors = new List<string>();
            }
            return employeeAttendanceResponseDto;
        }



        public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
        {
            var EmployeeToDelet = await _EmployeeAttendance_DL.DeleteEmployeeAttendance(guidEmployeeAttendanceId);
            return EmployeeToDelet != null;

        
        }


        public async Task<Dictionary<string, List<EmployeeAttendanceFieldDto>>> GetMonthlyEmployeeAttendanceAsync()
        {
            var monthlyAttendance = await _EmployeeAttendance_DL.GetMonthlyEmployeeAttendanceAsync();

            var result = new Dictionary<string, List<EmployeeAttendanceFieldDto>>();
            foreach (var monthYear in monthlyAttendance)
            {
                var dtoList = monthYear.Value
                    .Select(a => _mapper.Map<EmployeeAttendanceFieldDto>(a))
                    .ToList();
                result.Add(monthYear.Key, dtoList);
            }

            return result;
        }


        public async Task<List<string>> GetLeaveTypesAsync()
        {
            return await _EmployeeAttendance_DL.GetStaticLeaveTypesAsync();
        }

        public async Task<string> InsertCtcDetailsAsync(CtcInsertRequestDto request)
        {
            var employeeCtcId = await _EmployeeAttendance_DL.GetEmployeeCtcIdByEmployeeIdAsync(request.EmployeeId);
            if (employeeCtcId == null)
                return "EmployeeCtc not found for given EmployeeId.";

            foreach (var item in request.PayHeads)
            {
                var payHeadId = await _EmployeeAttendance_DL.GetPayHeadIdByNameAsync(item.PayHeadName);
                if (payHeadId == null)
                    return $"PayHead '{item.PayHeadName}' not found.";

                var detail = new EmployeeCtcDetail
                {
                    EmployeeCtcDetailId = Guid.NewGuid(),
                    EmployeeCtcId = employeeCtcId.Value,
                    PayHeadId = payHeadId.Value,
                    Value = item.Value,
                    Status = 1,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    CreatedBy = "System",
                    ModifiedBy = "System"
                };

                await _EmployeeAttendance_DL.InsertCtcDetailAsync(detail);
            }
            return "CTC Details inserted successfully.";
        }


        public async Task<List<CtcDetailResponseDto>> GetCtcDetailsAsync(Guid employeeId)
        {
            var ctcDetails = await _EmployeeAttendance_DL.GetCtcDetailsByEmployeeIdAsync(employeeId);

            if (ctcDetails == null || !ctcDetails.Any())
                return new List<CtcDetailResponseDto>();

            var result = ctcDetails.Select(x => new CtcDetailResponseDto
            {
                PayHeadName = x.PayHead.PayHeadName,  
                Value = x.Value
            }).ToList();

            return result;
        }




        //public async Task<EmployeeAttendanceResponseDto> CreateEmployeesAttendance(List<EmployeeCtcAndAttendanceDto> employeeCtcAndAttendanceList)
        //{
        //    EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto
        //    {
        //        IsSuccessfulEmployeeAttendenceDetail = false,
        //        Errors = new List<string>()
        //    };

        //    foreach (var dto in employeeCtcAndAttendanceList)
        //    {
        //        var attendanceEntity = new EmployeeAttendance
        //        {
        //            EmployeeId = dto.EmployeeId,
        //            UtilityFinancialYearId = dto.Attendance.UtilityFinancialYearId,
        //            AttendanceYear = dto.Attendance.AttendanceYear,
        //            AttendanceMonth = dto.Attendance.AttendanceMonth,
        //            WorkingDays = dto.Attendance.WorkingDays,
        //            PresentDays = dto.Attendance.PresentDays,
        //            AbsentDays = dto.Attendance.AbsentDays,
        //            Holidays = dto.Attendance.Holidays,
        //            WeekOffDays = dto.Attendance.WeekOffDays,
        //            CompOffDays = dto.Attendance.CompOffDays,
        //            LeavesAvailed = dto.Attendance.LeavesAvailed,
        //            ArrearDays = dto.Attendance.ArrearDays,
        //            TotalDaysPayable = dto.Attendance.TotalDaysPayable,
        //            Statu = dto.Attendance.Statu

        //        };
        //        var designation = new Designation()
        //        {
        //            DesignationName = dto.DesignationName
        //        };

        //        var previousData = await _EmployeeAttendance_DL.EmployeeAttendanceByEmployeeIdMonthAndYear(
        //            attendanceEntity.EmployeeId, attendanceEntity.AttendanceMonth, attendanceEntity.AttendanceYear
        //        );

        //        if (previousData != null)
        //        {
        //            await _EmployeeAttendance_DL.DeleteEmployeeAttendance(previousData.EmployeeAttendanceId);
        //        }

        //        var created = await _EmployeeAttendance_DL.CreateEmployeeAttendanceAsync(attendanceEntity);

        //        if (created == null)
        //        {
        //            ((List<string>)employeeAttendanceResponseDto.Errors).Add($"Failed to create attendance for EmployeeId: {dto.EmployeeId}");
        //            continue;
        //        }

        //        if (dto.PayHeads != null && dto.PayHeads.Any())
        //        {
        //            var ctcRequest = new CtcInsertRequestDto
        //            {
        //                EmployeeId = dto.EmployeeId,                      
        //                PayHeads = dto.PayHeads.Select(ph => new CtcPayHeadDto
        //                {
        //                    PayHeadName = ph.PayHeadName,
        //                    Value = ph.Value
        //                }).ToList()
        //            };

        //            var ctcInsertResult = await InsertCtcDetailsAsync(ctcRequest);

        //            if (!ctcInsertResult.Contains("success", StringComparison.OrdinalIgnoreCase))
        //            {
        //                ((List<string>)employeeAttendanceResponseDto.Errors).Add($"CTC insert failed for EmployeeId: {dto.EmployeeId} | Error: {ctcInsertResult}");

        //            }
        //        }
        //    }

        //    if (!employeeAttendanceResponseDto.Errors.Any())
        //    {
        //        employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
        //    }

        //    return employeeAttendanceResponseDto;
        //}


        public async Task<EmployeeAttendanceResponseDto> CreateEmployeesAttendance(List<EmployeeCtcAndAttendanceDto> employeeCtcAndAttendanceList)
        {
            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto
            {
                IsSuccessfulEmployeeAttendenceDetail = false,
                Errors = new List<string>()
            };

            if (employeeCtcAndAttendanceList == null || !employeeCtcAndAttendanceList.Any())
            {
                return employeeAttendanceResponseDto;
            }

            // Prefetch lookup data
            var employeeIds = employeeCtcAndAttendanceList.Select(x => x.EmployeeId).Distinct().ToList();
            var firstEntry = employeeCtcAndAttendanceList.First();
            var month = firstEntry.Attendance.AttendanceMonth;
            var year = firstEntry.Attendance.AttendanceYear;

            var existingAttendances = await _EmployeeAttendance_DL.GetEmployeeAttendancesAsync(employeeIds, month, year);
            var payHeads = await _EmployeeAttendance_DL.GetAllPayHeadsAsync();
            var leaveTypesMaster = await _EmployeeAttendance_DL.GetAllLeaveTypes();
            var employeeCtcs = await _EmployeeAttendance_DL.GetEmployeeCtcsByEmployeeIdsAsync(employeeIds);

            var payHeadLookup = payHeads
                .GroupBy(ph => ph.PayHeadName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().PayHeadId, StringComparer.OrdinalIgnoreCase);

            var leaveTypeLookup = leaveTypesMaster
                .GroupBy(lt => lt.LeaveTypeName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().LeaveTypeMasterId, StringComparer.OrdinalIgnoreCase);

            var employeeCtcLookup = employeeCtcs
                .GroupBy(ec => ec.EmployeeId)
                .ToDictionary(g => g.Key, g => g.First().EmployeeCtcId);

            // Delete existing attendances for the same month/year
            if (existingAttendances.Any())
            {
                _EmployeeAttendance_DL.RemoveEmployeeAttendances(existingAttendances);
            }

            var newAttendances = new List<EmployeeAttendance>();
            var ctcDetailsBatch = new List<EmployeeCtcDetail>();
            var leaveDetailsBatch = new List<EmployeeleaveDetail>();

            foreach (var dto in employeeCtcAndAttendanceList)
            {
                var attendanceEntity = new EmployeeAttendance
                {
                    EmployeeAttendanceId = Guid.NewGuid(), // Ensure unique ID
                    EmployeeId = dto.EmployeeId,
                    LeaveYearId = dto.Attendance.LeaveYearId,
                    AttendanceYear = dto.Attendance.AttendanceYear,
                    AttendanceMonth = dto.Attendance.AttendanceMonth,
                    WorkingDays = dto.Attendance.WorkingDays,
                    PresentDays = dto.Attendance.PresentDays,
                    AbsentDays = dto.Attendance.AbsentDays,
                    Holidays = dto.Attendance.Holidays,
                    WeekOffDays = dto.Attendance.WeekOffDays,
                    CompOffDays = dto.Attendance.CompOffDays,
                    LeavesAvailed = dto.Attendance.LeavesAvailed,
                    ArrearDays = dto.Attendance.ArrearDays,
                    TotalDaysPayable = dto.Attendance.TotalDaysPayable,
                    NormalDayOvertime = dto.Attendance.NormalDayOvertime,
                    WeekOfDayOvetime = dto.Attendance.WeekOfDayOvetime,
                    Status = dto.Attendance.Status,
                    AttendanceSourceEntry = dto.Attendance.AttendanceSourceEntry ?? "System",
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    CreatedBy = "System",
                    ModifiedBy = "System"
                };

                newAttendances.Add(attendanceEntity);

                // Handle CTC Details
                if (dto.PayHeads != null && dto.PayHeads.Any())
                {
                    if (employeeCtcLookup.TryGetValue(dto.EmployeeId, out var employeeCtcId))
                    {
                        foreach (var ph in dto.PayHeads)
                        {
                            if (payHeadLookup.TryGetValue(ph.PayHeadName, out var payHeadId))
                            {
                                ctcDetailsBatch.Add(new EmployeeCtcDetail
                                {
                                    EmployeeCtcDetailId = Guid.NewGuid(),
                                    EmployeeCtcId = employeeCtcId,
                                    PayHeadId = payHeadId,
                                    Value = ph.Value,
                                    Status = 1,
                                    CreatedDate = DateTime.Now,
                                    ModifiedDate = DateTime.Now,
                                    CreatedBy = "System",
                                    ModifiedBy = "System"
                                });
                            }
                        }
                    }
                }

                // Handle Leave Details
                if (dto.LeaveTypes != null && dto.LeaveTypes.Any())
                {
                    foreach (var leave in dto.LeaveTypes)
                    {
                        if (leaveTypeLookup.TryGetValue(leave.LeaveTypeName, out var leaveTypeMasterId))
                        {
                            leaveDetailsBatch.Add(new EmployeeleaveDetail
                            {
                                EmployeeleaveDetailID = Guid.NewGuid(),
                                EmployeeId = dto.EmployeeId,
                                LeaveTypeMasterId = leaveTypeMasterId,
                                LeaveYearId = dto.Attendance.LeaveYearId,
                                Availed = leave.LeavesAvailed
                            });
                        }
                    }
                }
            }

            // Perform Batch Operations
            await _EmployeeAttendance_DL.AddEmployeeAttendancesAsync(newAttendances);
            await _EmployeeAttendance_DL.AddOrUpdateCtcDetailsAsync(ctcDetailsBatch);
            await _EmployeeAttendance_DL.AddOrUpdateEmployeeLeaveDetailsAsync(leaveDetailsBatch);

            await _EmployeeAttendance_DL.SaveChangesAsync();

            employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            return employeeAttendanceResponseDto;
        }



        public async Task<Dictionary<string, List<EmployeeAttendancesFieldDto>>> GetMonthlyEmployeeAttendancesAsync()
        {
            var monthlyAttendance = await _EmployeeAttendance_DL.GetMonthlyEmployeeAttendanceAndctc();

            var result = new Dictionary<string, List<EmployeeAttendancesFieldDto>>();

            foreach (var monthYear in monthlyAttendance)
            {
                var dtoList = new List<EmployeeAttendancesFieldDto>();

                foreach (var attendance in monthYear.Value)
                {
                    var dto = _mapper.Map<EmployeeAttendancesFieldDto>(attendance);

                    var ctcDetails = await _EmployeeAttendance_DL.GetCtcDetailsByEmployeeIdAsync(attendance.EmployeeId);

                    dto.CtcDetails = ctcDetails?.Select(ctc => new CtcDetailResponseDto
                    {
                        PayHeadName = ctc.PayHead.PayHeadName,
                        Value = ctc.Value
                    }).ToList();

                    dtoList.Add(dto);
                }

                result.Add(monthYear.Key, dtoList);
            }

            return result;
        }



        public async Task ArchiveOldAttendancesAsync()
        {
            try
            {
                string tableName = "EmployeeAttendances";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;
                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldAttendances = await _EmployeeAttendance_DL.GetOldEmployeeAttendencesAsync(cutoffDate);
                if (!oldAttendances.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldAttendances.Select(x => new Hist_EmployeeAttendance
                {
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeId = x.EmployeeId,
                    LeaveYearId = x.LeaveYearId,
                    AttendanceMonth = x.AttendanceMonth,
                    AttendanceYear = x.AttendanceYear,
                    WorkingDays = x.WorkingDays,
                    PresentDays = x.PresentDays,
                    AbsentDays = x.AbsentDays,
                    Holidays = x.Holidays,
                    WeekOffDays = x.WeekOffDays,
                    CompOffDays = x.CompOffDays,
                    LeavesAvailed = x.LeavesAvailed,
                    ArrearDays = x.ArrearDays,
                    TotalDaysPayable = x.TotalDaysPayable,
                    NormalDayOvertime = x.NormalDayOvertime,
                    WeekOfDayOvetime = x.WeekOfDayOvetime,
                    Status = x.Status,
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _EmployeeAttendance_DL.AddHistoryRecordsAsync(historyData);

                _EmployeeAttendance_DL.RemoveOldAttendences(oldAttendances);

                await _EmployeeAttendance_DL.SaveChangesAsync();

                Console.WriteLine($" Archived {historyData.Count} employee attendance records successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old employee attendances.", ex);
            }
        }




        public async   Task<List<Hist_Employeemovement>> GetAllHist_EmployeeMovement()
        {
             var data = await _EmployeeAttendance_DL.GetAllHist_EmployeeMovement();
            return data;
        }


        public async Task<List<Hist_EmployeeAttendance>> GetAllHist_EmployeeAttendence()
        {
            var data = await _EmployeeAttendance_DL.GetAllHist_EmployeeAttendence();
            return data;
        }


        public async  Task<List<Hist_EmployeeAttendance>> GetAllEmployeeHistoryAttendance()
        {
            var data = await _EmployeeAttendance_DL.GetAllEmployeeHistoryAttendance();
            return data;
        }

        public async Task<List<Hist_Employeemovement>> GetAllEmployeeMovementHistory()
        {
            var data = await _EmployeeAttendance_DL.GetAllEmployeeMovementHistory();
            return data;    
        }
    }
}
