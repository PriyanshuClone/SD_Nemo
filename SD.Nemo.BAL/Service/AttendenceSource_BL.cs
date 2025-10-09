using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static SD.Nemo.BAL.DtoModels.HolidayMasterDto;
using static SD.Nemo.DAL.Repositories.AttendenceSource_DL;

namespace SD.Nemo.BAL.Service
{
    public class AttendenceSource_BL : IAttendenceSource_BL
    {

        private readonly IAttendenceSource_DL _attendence;
        private readonly IMapper _mapper;
        private readonly IOtpService_BL _otpService;
        public AttendenceSource_BL(IAttendenceSource_DL attendence, IMapper mapper, IOtpService_BL otpService)
        {
            _attendence = attendence;
            _mapper = mapper;
            _otpService = otpService;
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

        public async Task<AttendenceSourcesDto> GetAttendenceByIdAsync(Guid id)
        {
            var attendence = await _attendence.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<AttendenceSourcesDto>(attendence);
        }


        public async Task<IEnumerable<AttendenceSourcesDto>> GetAttendencesAsync()
        {
            Log.Information("Entering GetAttendencesAsync method in Business Layer");
            Log.Information("Attempting to fetch GetAttendencesAsync data from the databaselayer...");
            var attendences = await _attendence.GetAttendencesAsync();
            var attendenceDtos = _mapper.Map<IEnumerable<AttendenceSourcesDto>>(attendences);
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

        public async Task CreateMovementAsync(EmployeeMovementDto movementDto)
        {
            try
            {
                TimeZoneInfo indianZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime movementTimeInIST = TimeZoneInfo.ConvertTimeFromUtc(movementDto.MovementTime, indianZone);
                movementDto.MovementTime = movementTimeInIST;
                var movement = _mapper.Map<EmployeeMovement>(movementDto);
                await _attendence.CreateMovementAsync(movement);

                Console.WriteLine($"Movement created successfully at: {movement.MovementTime}");



                if (movementDto.MovementType.Equals("Out", StringComparison.OrdinalIgnoreCase))
                {
                    bool isOvertimeAllowed = await _attendence.IsOvertimeAllowedAsync(movementDto.EmployeeId);

                    if (isOvertimeAllowed)
                    {
                        await _attendence.UpsertOvertimeAfterCheckoutAsync(
                            movementDto.EmployeeId,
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


        public async Task<List<Employeeselfmomentdto>> GetAllMovementsAsyncc()
        {
            var movements = await _attendence.GetAllMovementsAsyncc();
            return _mapper.Map<List<Employeeselfmomentdto>>(movements);
        }


        ////Employee movement Register----------------------------------
        public async Task<List<EmployeeMovemenetRegisterDto>> EmployeeMovementRegister(DateTime startDate, DateTime endDate)
        {
            try
            {
                var movements = await _attendence.EmployeeMovemenetRegister(startDate, endDate);

                if (movements == null || !movements.Any())
                {
                    throw new Exception("No records found");
                }

                var groupedMovements = movements
                    .GroupBy(m => m.EmployeeId)
                    .Select(g => new EmployeeMovemenetRegisterDto
                    {
                        EmployeeId = g.Key,
                        EmployeeCode = g.First().EmployeeBasicDetails?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{g.First().EmployeeBasicDetails?.EmployeeFirstName ?? "Not Provided"} " +
                        $"{g.First().EmployeeBasicDetails?.EmployeeLastName ?? "Not Provided"}",

                        Movements = g.Select(m => new MovementDto
                        {
                            MovementID = m.MovementID,
                            SourceID = m.SourceID,
                            Time = m.MovementTime,
                            Type = m.MovementType,
                            Source = m.AttendanceSources?.Type ?? "Not Provided"
                        }).ToList(),

                    }).ToList();

                return groupedMovements;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<AttendencePolicy> AddPolicyAsync(AttendencePolicy policy)
        {
            if (policy.LateInToHalfDay <= 0 || policy.EarlyOutToHalfDay <= 0)
                throw new System.Exception("LateInToHalfDay & EarlyOutToHalfDay must be > 0");

            return await _attendence.CreatePolicyAsync(policy);
        }

        public async Task<List<AttendencePolicy>> GetPoliciesAsync()
        {
            return await _attendence.GetAllPoliciesAsync();
        }



        public async Task<List<AttendanceDtos>> EvaluateAttendance(DateTime date)
        {
            var data = await _attendence.EvaluateAttendance(date);
            return data;

        }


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
                    .GroupBy(m => m.EmployeeId)
                    .Select(g => new EmployeeDailySummaryDto
                    {
                        EmployeeId = g.Key,
                        MovementID = g.First().MovementID,
                        SourceID = g.First().SourceID,
                        MovementTime = g.First().MovementTime,
                        ManagerId = g.First().EmployeeBasicDetails?.ManagerId ?? Guid.Empty,
                        ManagerName = $"{g.First().EmployeeBasicDetails?.Manager?.EmployeeFirstName ?? "Not Provided"} " +
                      $"{g.First().EmployeeBasicDetails?.Manager?.EmployeeLastName ?? "Not Provided"}",


                        EmployeeCode = g.First().EmployeeBasicDetails?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{g.First().EmployeeBasicDetails?.EmployeeFirstName ?? "Not Provided"} " +
                                       $"{g.First().EmployeeBasicDetails?.EmployeeLastName ?? "Not Provided"}",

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
                EmployeeId = em.EmployeeId,
                EmployeeCode = em.EmployeeBasicDetails.EmployeeCode,
                EmployeeName = $"{em.EmployeeBasicDetails.EmployeeFirstName} {em.EmployeeBasicDetails.EmployeeLastName}",
                ManagerId = em.EmployeeBasicDetails.ManagerId ?? Guid.Empty,
                ManagerName = em.EmployeeBasicDetails.Manager != null
                    ? $"{em.EmployeeBasicDetails.Manager.EmployeeFirstName} {em.EmployeeBasicDetails.Manager.EmployeeLastName}"
                    : "No Manager",
                MovementID = em.MovementID,
                SourceID = em.SourceID,
                MovementTime = em.MovementTime,

            }).ToList();
        }





        // Holiday master---------------------------------------

        public async Task AddholidayMaster(HolidayMasterDto masterDto)
        {
            var Master = _mapper.Map<HolidayMaster>(masterDto);
            await _attendence.AddholidayMaster(Master);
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
            if (requestDto.RequestType == "Leave")
            {
                requestDto.RegularizationTypeName = "";
                requestDto.CheckType = "";
                requestDto.RequestStatus = "Pending";
            }
            else if (requestDto.RequestType == "Attendance")
            {
                requestDto.TotalDays = 0;
                requestDto.RequestStatus = "Pending";
            }
            else
            {
                throw new ArgumentException("Invalid RequestType. Must be 'Leave' or 'Attendance'.");
            }


            var master = _mapper.Map<AttendanceRegularizationRequest>(requestDto);
            await _attendence.AddRegularizationRequest(master);
        }




        //AttendenceModuleSetup
        //public async Task AddAttendanceSetupAsync(AttendanceSetupDto dto)
        //{
        //    Log.Information("Entered AddAttendanceSetupAsync in BL with data: {@AttendanceSetupDto}", dto);
        //    if (dto == null)
        //    {
        //        Log.Warning("AddAttendanceSetupAsync received null AttendanceSetupDto");
        //        throw new ArgumentException("Invalid input data.");
        //    }

        //    try
        //    {
        //        var setup = _mapper.Map<TblAttendenceModuleSetup>(dto);
        //        Log.Information("Mapped AttendanceSetupDto to TblAttendenceModuleSetup: {@MappedSetup}", setup);
        //        setup.Weeklyoffs = dto.WeeklyOffDays.Select(day => new Weeklyoff
        //        {
        //            WeeklyOffDay = day,
        //             CreatedBy = setup.CreatedBy,               // set from parent or session
        //            CreatedDate = DateTime.UtcNow,             // or DateTime.Now
        //            ModifiedBy = setup.CreatedBy,
        //            ModifiedDate = DateTime.UtcNow


        //        }).ToList();
        //        Log.Information("WeeklyOffDays mapped: {@Weeklyoffs}", setup.Weeklyoffs);
        //        await _attendence.AddAttendanceSetupAsync(setup);
        //        Log.Information("Successfully called _attendence.AddAttendanceSetupAsync");
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(ex, "Exception in AddAttendanceSetupAsync for input: {@AttendanceSetupDto}", dto);
        //        throw; 
        //    }

        //}

        public async Task AddAttendanceSetupAsync(AttendanceSetupDto dto)
        {

            Log.Information("Entered AddAttendanceSetupAsync in BL with data: {@AttendanceSetupDto}", dto);

            if (dto == null)
            {
                Log.Warning("AddAttendanceSetupAsync received null AttendanceSetupDto");
                throw new ArgumentException("Invalid input data.");
            }

            try
            {
                // Step 1: Create & insert main Attendance Setup
                var setup = new TblAttendenceModuleSetup
                {
                    AttendenceModuleId = dto.AttendenceModuleId == Guid.Empty ? Guid.NewGuid() : dto.AttendenceModuleId,
                    WorkWeekStart = dto.WorkWeekStart,
                    WorkWeekEnd = dto.WorkWeekEnd,
                    FlexibleWeeklyOff = dto.FlexibleWeeklyOff,
                    CompanyBranchId = dto.BranchId,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = "System",     // You can replace with actual user if available
                    ModifiedBy = "System"
                };

                await _attendence.AddAttendanceSetupAsync(setup);
                Log.Information("Inserted TblAttendenceModuleSetup: {@setup}", setup);

                // Step 2: Insert each WeeklyOff separately
                foreach (var day in dto.WeeklyOffDays)
                {
                    var weeklyOff = new Weeklyoff
                    {
                        weeklyoffId = Guid.NewGuid(),
                        WeeklyOffDay = day,
                        AttendenceModuleId = setup.AttendenceModuleId,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        CreatedBy = "System",
                        ModifiedBy = "System"
                    };

                    await _attendence.AddWeeklyOffAsync(weeklyOff);
                    Log.Information("Inserted WeeklyOff: {@weeklyOff}", weeklyOff);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception in AddAttendanceSetupAsync for input: {@AttendanceSetupDto}", dto);
                throw;
            }
        }



        public async Task UpdateAttendenceSetup(Guid id, AttendanceSetupDto attendanceSetup)
        {
            var master = await _attendence.GetAttendanceSetupBygIdAsync(id);
            if (attendanceSetup == null)
            {
                throw new ArgumentException("Invalid input data.");
            }
            if (master == null)
            {
                throw new Exception("Attendance setup not found.");
            }

            _mapper.Map(attendanceSetup, master);

            master.Weeklyoffs = attendanceSetup.WeeklyOffDays.Select(day => new Weeklyoff
            {
                WeeklyOffDay = day,
            }).ToList();

            await _attendence.UpdateAttendenceSetup(master);
        }


        public async Task<List<AttendancebranchSetupDto>> GetAllAttendanceSetupsAsync()
        {

            var setups = await _attendence.GetAllAttendanceSetupsAsync();
            var dtoList = setups.Select(setup =>
            {
                var dto = _mapper.Map<AttendancebranchSetupDto>(setup);
                dto.WeeklyOffDays = setup.Weeklyoffs.Select(w => w.WeeklyOffDay).ToList();
                return dto;
            }).ToList();

            return dtoList;
        }


        public async Task<AttendancebranchSetupDto> GetAttendanceSetupByIdAsync(Guid id)
        {
            var setup = await _attendence.GetAttendanceSetupBygIdAsync(id);

            if (setup == null)
                throw new Exception("Attendance Setup not found");

            var dto = _mapper.Map<AttendancebranchSetupDto>(setup);
            dto.WeeklyOffDays = setup.Weeklyoffs.Select(w => w.WeeklyOffDay).ToList();

            return dto;
        }



        public async Task DeleteAttendanceSetupAsync(Guid id)
        {
            await _attendence.DeleteAttendanceSetupAsync(id);
        }


        //leave Master
        public async Task AddLeaveMasterAsync(Leavemasterdto dto)
        {
            var Master = _mapper.Map<TblLeaveTypeMaster>(dto);

            Master.CreatedDate = DateTime.UtcNow;
            Master.ModifiedDate = DateTime.UtcNow;
            Master.CreatedBy = "System";
            Master.ModifiedBy = "System";
            await _attendence.AddLeaveMasterAsync(Master);

        }


        public async Task<IEnumerable<Leavemastersdto>> GetAllLeaveMasterAsync()
        {
            var Master = await _attendence.GetAllLeaveMasterAsync();
            var Masterdto = _mapper.Map<IEnumerable<Leavemastersdto>>(Master);
            return Masterdto;
        }


        public async Task<Leavemastersdto> GetAllLeaveMasterbyid(Guid id)
        {
            var attendence = await _attendence.GetAllLeaveMasterbyid(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<Leavemastersdto>(attendence);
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

        //leaveSettingMaster
        public async Task AddLeaveSettingMasterAsync(LeaveSettingmasterDto dto)
        {
            var properties = typeof(LeaveSettingmasterDto).GetProperties();



            foreach (var property in properties)
            {
                if (property.PropertyType == typeof(int) || property.PropertyType == typeof(double) || property.PropertyType == typeof(decimal))
                {
                    var value = Convert.ToDouble(property.GetValue(dto));
                    if (value < 0)
                    {
                        throw new ArgumentException($"{property.Name} cannot be negative.");
                    }
                }
            }
            if (dto.RegularLeaveAccrual <= 0)
            {
                throw new ArgumentException("RegularLeaveAccrual must be greater than 0.");
            }
            if (dto.AccrualDay < 1 || dto.AccrualDay > 31)
            {
                throw new ArgumentException("AccrualDay must be between 1 and 31.");
            }
            var Master = _mapper.Map<TblLeaveSettingMaster>(dto);
            Master.CreatedDate = DateTime.UtcNow;
            Master.ModifiedDate = DateTime.UtcNow;
            Master.CreatedBy = "System";
            Master.ModifiedBy = "System";
            await _attendence.AddLeaveSettingMasterAsync(Master);
        }


        public async Task<IEnumerable<LeaveSettingmasterDto>> GetAllLeaveSettingMasterAsync()
        {
            var Master = await _attendence.GetAllLeaveSettingMasterAsync();
            var Masterdto = _mapper.Map<IEnumerable<LeaveSettingmasterDto>>(Master);
            return Masterdto;
        }

        public async Task<List<LeaveSettingbranchmasterDto>> GetAllLeaveSettingsWithBranchesAsync()
        {
            var leaveSettings = await _attendence.GetAllLeaveSettingMasterAsync();

            var result = leaveSettings.Select(ls => new LeaveSettingbranchmasterDto
            {
                LeaveSettingMasterId = ls.LeaveSettingMasterId,
                ProbationPeriod = ls.ProbationPeriod,
                RegularLeaveAccrual = ls.RegularLeaveAccrual,
                ProbationLeaveAccrual = ls.ProbationLeaveAccrual,
                AccrualFrequency = ls.AccrualFrequency,
                LeaveType = ls.LeaveType,
                AccrualDay = ls.AccrualDay,
                ProRatedAccrual = ls.ProRatedAccrual,
                BranchId = ls.CompanyBranchId,
                BranchName = ls.CompanyBranch != null ? ls.CompanyBranch.CompanyBranchName : string.Empty,
                Status = ls.Status
            }).ToList();

            return result;
        }




        public async Task<LeaveSettingmasterDto> GetAllLeaveSettingMasterbyid(Guid id)
        {
            var attendence = await _attendence.GetAllLeaveSettingMasterbyid(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<LeaveSettingmasterDto>(attendence);
        }


        public async Task<LeaveSettingbranchmasterDto> GetLeaveSettingMasterByIdAsync(Guid id)
        {
            var leaveSetting = await _attendence.GetAllLeaveSettingMasterbyid(id);

            if (leaveSetting == null)
                return null;

            var result = new LeaveSettingbranchmasterDto
            {
                LeaveSettingMasterId = leaveSetting.LeaveSettingMasterId,
                ProbationPeriod = leaveSetting.ProbationPeriod,
                RegularLeaveAccrual = leaveSetting.RegularLeaveAccrual,
                ProbationLeaveAccrual = leaveSetting.ProbationLeaveAccrual,
                AccrualFrequency = leaveSetting.AccrualFrequency,
                LeaveType = leaveSetting.LeaveType,
                AccrualDay = leaveSetting.AccrualDay,
                ProRatedAccrual = leaveSetting.ProRatedAccrual,
                BranchId = leaveSetting.CompanyBranchId,
                BranchName = leaveSetting.CompanyBranch != null ? leaveSetting.CompanyBranch.CompanyBranchName : string.Empty,
                Status = leaveSetting.Status
            };

            return result;
        }



        public async Task UpdateLeaveSettingMasterAsync(Guid id, LeaveSettingmasterDto dto)
        {
            var Master = await _attendence.GetAllLeaveSettingMasterbyid(id);
            if (Master == null)
            {
                return;
            }
            _mapper.Map(dto, Master);
            await _attendence.UpdateLeaveSettingMasterAsync(Master);
        }
        public async Task DeleteLeaveSettingMastersync(Guid id)
        {
            await _attendence.DeleteLeaveSettingMaster(id);
        }



        public async Task<List<ManagerApprovelDto>> GetManagerApprovel()
        {
            var attendanceRequests = await _attendence.GetManagerApprovel();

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
                DateOfRegularization = a.DateOfRegularization,
                ReasonForRegularization = a.ReasonForRegularization,
                RegularizationTypeId = a.RegularizationTypeId,
                ApproverStatus = a.RegularizationTypeMasters.LeaveRequestStatuses
                                    .FirstOrDefault()?.ApproverStatus ?? 0,


                ManagerId = a.EmployeeBasicDetails.Manager?.EmployeeId,

                Manager = a.EmployeeBasicDetails.Manager != null ? new EmployeeBasicDetail
                {
                    EmployeeId = a.EmployeeBasicDetails.Manager.EmployeeId,
                    EmployeeFirstName = a.EmployeeBasicDetails.Manager.EmployeeFirstName,
                    EmployeeMiddleName = a.EmployeeBasicDetails.Manager.EmployeeMiddleName,
                    EmployeeLastName = a.EmployeeBasicDetails.Manager.EmployeeLastName,
                    EmployeeCode = a.EmployeeBasicDetails.Manager.EmployeeCode
                } : null,

            }).ToList();

            return managerApprovals;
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
                DateOfRegularization = a.DateOfRegularization,
                ReasonForRegularization = a.ReasonForRegularization,
                RegularizationTypeId = a.RegularizationTypeId,
                ApproverStatus = a.RegularizationTypeMasters.LeaveRequestStatuses
                                .FirstOrDefault()?.ApproverStatus ?? 0,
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


        public async Task AddLeaveRequestAsync(LeaveStatusRequestDto dto)
        {
            if (Enum.IsDefined(typeof(LeaveRequestStatusEnum), dto.ApproverStatus))
            {
                var Master = _mapper.Map<LeaveRequestStatus>(dto);

                Master.ApproverStatus = dto.ApproverStatus;
                await _attendence.AddLeaveRequestAsync(Master);
            }
            else
            {
                throw new ArgumentException("Invalid leave request status value");
            }
        }

        ///leave Apply

        public async Task AddleaveApply(LeaveapplyDto dto)
        {
            var leave = _mapper.Map<LeaveApply>(dto);

            var employee = await _attendence.GetEmployeeByIdAsync(leave.EmployeeId);

            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            var rejectedLeaves = await _attendence.GetRejectedLeavesByEmployeeIdAsync(leave.EmployeeId);

            foreach (var rejected in rejectedLeaves)
            {
                if (!(leave.Enddate < rejected.Startdate || leave.Startdate > rejected.Enddate))
                {
                    throw new Exception("You cannot reapply for dates that were already rejected.");
                }
            }

            var probationEndDate = employee.DateOfJoining.Value.AddMonths(6);

            if (DateTime.Today < probationEndDate)
            {
                leave.RequestStatus = "Pending (Probation Period)";
            }
            else
            {
                if (string.IsNullOrEmpty(leave.RequestStatus))
                {
                    leave.RequestStatus = "Pending";
                }
            }

            var updated = await _attendence.UpdateEmployeeLeaveCountsAsync(leave.EmployeeId, leave.LeavetypeId.Value, leave.Startdate, leave.Enddate);

            if (!updated)
            {
                throw new Exception("Leave counts could not be updated.");
            }

            await _attendence.AddLeaveApply(leave);
        }


        public async Task<string> AddLeaveApplyAsync(LeaveapplyDto dto, Guid financialYearId)
        {
            var leave = _mapper.Map<LeaveApply>(dto);

            var employee = await _attendence.GetEmployeeByIdAsync(leave.EmployeeId);
            if (employee == null) throw new Exception("Employee not found");

            var leaveSetting = await _attendence.GetLeaveSettingByLeaveSettingMasterIdAsync(leave.LeaveSettingMasterId.Value);
            if (leaveSetting == null) throw new Exception("Leave setting not found");

            var probationEndDate = employee.DateOfJoining?.AddMonths(leaveSetting.ProbationPeriod);
            bool isProbation = probationEndDate.HasValue && DateTime.Today < probationEndDate.Value;

            int totalLeaveDays = (leave.Enddate - leave.Startdate).Days + 1;

            var empLeaveBalance = await _attendence.GetEmployeeLeaveDetailsAsync(leave.EmployeeId, leave.LeavetypeId.Value, financialYearId);
            if (empLeaveBalance == null)
            {
                throw new Exception("Leave balance not found");
            }

            if (empLeaveBalance.TotalAvailable < totalLeaveDays)
            {
                throw new Exception($"Insufficient leave balance. Available: {empLeaveBalance.TotalAvailable}, Requested: {totalLeaveDays}");
            }

            int monthlyAllowedLeaves = isProbation
                ? Convert.ToInt32(leaveSetting.ProbationLeaveAccrual)
                : Convert.ToInt32(leaveSetting.RegularLeaveAccrual);

            var appliedLeavesThisMonth = await _attendence.GetTotalLeavesAppliedThisMonthAsync(
                leave.EmployeeId,
                leave.LeavetypeId.Value,
                leave.Startdate.Month,
                leave.Startdate.Year
            );

            if ((appliedLeavesThisMonth + totalLeaveDays) > monthlyAllowedLeaves)
            {
                throw new Exception($"Monthly limit exceeded. Allowed: {monthlyAllowedLeaves}, Already applied: {appliedLeavesThisMonth}, Requested: {totalLeaveDays}");
            }

            leave.RequestStatus = isProbation ? "Pending (Probation)" : "Pending";

            await _attendence.AddLeaveApply(leave);

            empLeaveBalance.TotalApplied += totalLeaveDays;
            empLeaveBalance.TotalAvailable -= totalLeaveDays;
            empLeaveBalance.ModifiedDate = DateTime.UtcNow;
            empLeaveBalance.ModifiedBy = "System";
            return leave.RequestStatus;
        }


        public async Task AccrueMonthlyLeavesAsync(Guid financialYearId)
        {
            var allEmployees = await _attendence.GetAllEmployeesAsync();
            var leaveSettings = await _attendence.GetAllLeaveSettingsAsync();

            foreach (var employee in allEmployees)
            {
                foreach (var setting in leaveSettings)
                {

                    var leaveTypeId = await _attendence.GetLeaveTypeIdByNameAsync(setting.LeaveType);
                    if (leaveTypeId == null) continue;

                    var probationEndDate = employee.DateOfJoining?.AddMonths(setting.ProbationPeriod);
                    bool isProbation = probationEndDate.HasValue && DateTime.Today < probationEndDate.Value;

                    int monthlyAccrual = isProbation
                        ? Convert.ToInt32(setting.ProbationLeaveAccrual)
                        : Convert.ToInt32(setting.RegularLeaveAccrual);

                    var empLeaveDetail = await _attendence.GetEmployeeLeaveDetailsAsync(employee.EmployeeId, leaveTypeId.Value, financialYearId);

                    if (empLeaveDetail == null)
                    {
                        empLeaveDetail = new EmployeeleaveDetail
                        {
                            EmployeeId = employee.EmployeeId,
                            LeavetypeId = leaveTypeId.Value,
                            UtilityFinancialYearId = financialYearId,
                            TotalEntitlement = monthlyAccrual,
                            TotalAvailable = monthlyAccrual,
                            CreatedDate = DateTime.Now
                        };
                        await _attendence.AddEmployeeLeaveDetailsAsync(empLeaveDetail);
                    }
                    else
                    {
                        empLeaveDetail.TotalEntitlement += monthlyAccrual;
                        empLeaveDetail.TotalAvailable += monthlyAccrual;
                        empLeaveDetail.ModifiedDate = DateTime.Now;

                        await _attendence.UpdateEmployeeLeaveDetailsAsync(empLeaveDetail);
                    }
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

                    var prevLeaveDetail = await _attendence.GetEmployeeLeaveDetailsAsync(employee.EmployeeId, leaveType.LeavetypeId, previousYearId);
                    if (prevLeaveDetail == null) continue;

                    int carryBalance = Convert.ToInt32(prevLeaveDetail.TotalAvailable);


                    var newLeaveDetail = await _attendence.GetEmployeeLeaveDetailsAsync(employee.EmployeeId, leaveType.LeavetypeId, newYearId);

                    if (newLeaveDetail == null)
                    {
                        newLeaveDetail = new EmployeeleaveDetail
                        {
                            EmployeeId = employee.EmployeeId,
                            LeavetypeId = leaveType.LeavetypeId,
                            UtilityFinancialYearId = newYearId,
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


        public async Task<List<LeaveapplyResponseDto>> GetEmployeeLeaveDetails(Guid employeeId)
        {
            var leaveApplications = await _attendence.GetEmployeeLeaveDetails(employeeId);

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
                        LeaveTypeId = leave.LeaveTypeMaster.LeavetypeId,
                        LeaveTypeName = leave.LeaveTypeMaster.LeavetypeName
                    });
                }
            }

            return leaveDtos;
        }




        public async Task AddLeaveDetail(EmployeeleavedetailDto dto)
        {
            var leave = new EmployeeleaveDetail
            {
                EmployeeId = dto.EmployeeId,
                UtilityFinancialYearId = dto.UtilityFinancialYearId,
                LeavetypeId = dto.LeavetypeId,
                TotalEntitlement = dto.TotalEntitlement,
                TotalEcumulated = dto.TotalAccumulated,
                Availed = dto.Availed,
                TotalAvailable = dto.TotalAvailable,
                TotalApplied = dto.TotalApplied,
            };

            await _attendence.Addleavedetails(leave);
        }


        public async Task<List<EmployeeleavedetailResponseDto>> GetAllLeaveDetails()
        {
            var data = await _attendence.GetAllLeavedetails();

            return data.Select(x => new EmployeeleavedetailResponseDto
            {
                EmployeeleaveDetailID = x.EmployeeleaveDetailID,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeBasicDetail?.EmployeeFirstName,
                UtilityFinancialYearId = x.UtilityFinancialYearId,
                LeavetypeId = x.LeavetypeId,
                LeaveTypeName = x.TblLeaveTypeMaster?.LeavetypeName,
                TotalEntitlement = x.TotalEntitlement,
                TotalAccumulated = x.TotalEcumulated,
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
                UtilityFinancialYearId = x.UtilityFinancialYearId,
                LeavetypeId = x.LeavetypeId,
                LeaveTypeName = x.TblLeaveTypeMaster?.LeavetypeName,
                TotalEntitlement = x.TotalEntitlement,
                TotalAccumulated = x.TotalEcumulated,
                Availed = x.Availed,
                TotalAvailable = x.TotalAvailable,
                TotalApplied = x.TotalApplied,
            }).ToList();
        }




        public async Task<bool> UpdateLoanRequestStatusAsync(Guid id, string? status)
        {
            return await _attendence.UpdateColumnLeaveRequest(id, status);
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


        public async Task<string> SaveEmployeeAttendanceAsync(Guid employeeId, string month, string year, Guid BranchOTSettingID)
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
                    Statu = e.Statu,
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

            return await _attendence.SaveBasicDetailTempAsync(basicDetailDto, submittedBy);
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

            return await _attendence.SaveEmployeeDetailsTempAsync(basicDetailDto, submittedBy);
        }


        public async Task<bool> UpdateBasicDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBasicdetaildto basicDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateBasicDetailTempByEmployeeIdAsync(employeeId, basicDetailDto, modifiedBy);
            return data;

        }

        public async Task<bool> UpdatepersonalDetailTempByEmployeeIdAsync(Guid employeeId, EmployeePersonalDetailsDto personalDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatepersonalDetailTempByEmployeeIdAsync(employeeId, personalDetailDto, modifiedBy);
            return data;
        }

        public async Task<bool> UpdatecontactDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeContactDetailsDto contactDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatecontactDetailTempByEmployeeIdAsync(employeeId, contactDetailDto, modifiedBy);
            return data;
        }

        public async Task<bool> UpdateAddressDetailTempByEmployeeIdAsync(Guid employeeId, AddressDetailRequestsDto addressDetailDto, string modifiedBy)
        {

            var data = await _attendence.UpdateAddressDetailTempByEmployeeIdAsync(employeeId, addressDetailDto, modifiedBy);
            return data;

        }

        public async Task<string> UpdateFamilyDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeFamilyDetailsDto> familyDetailDto, string modifiedBy)
        {

            var result = await _attendence.UpdateFamilyDetailTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);
            return result;
        }

        public async Task<string> UpdateFamilycontactDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeContactDetaalFamilyDto> contactfamilydto, string modifiedBy)
        {
            var data = await _attendence.UpdateFamilycontactDetailTempByEmployeeIdAsync(employeeId, contactfamilydto, modifiedBy);
            return data;
        }



        public async Task<string> UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(Guid employeeId, List<EmployeeIdentificationProofsDto> IdentificationProofs, string modifiedBy)
        {
            var data = await _attendence.UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(employeeId, IdentificationProofs, modifiedBy);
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

            return await _attendence.SaveBankDetailTempAsync(bankDetailDto, submittedBy);
        }


        public async Task<bool> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateBankDetailTempByEmployeeIdAsync(employeeId, bankDetailDto, modifiedBy);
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
            return data;
        }

        public async Task<bool> UpdateEducationDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeEducationDetailsDto educationDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateEducationDetailTempByEmployeeIdAsync(employeeId, educationDetailDto, modifiedBy);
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
            return data;
        }


        public async Task<bool> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, EmployeeStatutoriesIdentityNoDto statutoriesDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdateStatutoriesTempByEmployeeIdAsync(employeeId, statutoriesDetailDto, modifiedBy);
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
            return data;
        }

        public async Task<bool> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, EmployeeFamilyDetailsDto familyDetailDto, string modifiedBy)
        {
            var data = await _attendence.UpdatefamilyTempByEmployeeIdAsync(employeeId, familyDetailDto, modifiedBy);
            return data;

        }

        public async Task<Guid> SaveemployeenomineedetailsTempAsync(EmployeeNomineesDto nomineeDto, string submittedBy)
        {

            var data = await _attendence.SaveemployeenomineedetailsTempAsync(nomineeDto, submittedBy);
            return data;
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
            return data;
        }





        public async Task<bool> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, EmployeeMedicalDetailDto medicaldto, string modifiedby)
        {
            var data = await _attendence.UpdateEmployeeMedicalDetailsByEmployeeIdAsync(employeeId, medicaldto, modifiedby);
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
            return data;
        }


        public async Task<bool> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, PfPreviousEmployeeDetailsDto previousDto, string modifiedBy)
        {
            var data = await _attendence.UpdatepfpreviousTempByEmployeeIdAsync(employeeId, previousDto, modifiedBy);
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
            return data;
        }


        public async Task<bool> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, DeclarationAndAgreementDto declarationDto, string modifiedBy)
        {
            var data = await _attendence.UpdateEmployeeDecelarationByEmployeeIdAsync(employeeId, declarationDto, modifiedBy);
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



        public async Task<List<HRReview>> GetHRReview(string status)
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
                LeavetypeId = l.LeavetypeId,
                EmployeeId = l.EmployeeId,
                LeavetypeName = l.LeavetypeName,
                BranchId = l.CompanyBranchId ?? Guid.Empty,
                Description = l.Description,
                PaidLeave = l.PaidLeave,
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
                .Where(b => b.LeavetypeId != null)
                .ToDictionary(b => b.LeavetypeId.Value, b => b);

            var result = leaveTypes.Select(l =>
            {

                balanceDict.TryGetValue(l.LeavetypeId, out var balance);

                return new LeavemasterWithBalanceDto
                {
                    LeavetypeId = l.LeavetypeId,
                    EmployeeId = employeeId,
                    LeavetypeName = l.LeavetypeName,
                    BranchId = l.CompanyBranchId ?? Guid.Empty,
                    Description = l.Description,
                    PaidLeave = l.PaidLeave,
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
                LeavetypeId = x.LeavetypeId,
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


        public async Task<EmployeeLeaveEncashmentDtos> ApproveLeaveEncashmentAsync( Guid encashmentId,Guid managerId,Guid utilityFinancialYearId,Guid payHeadId,string actionType 
)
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
                LeaveTypeName = e.LeaveType?.LeavetypeName,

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

    }

}







