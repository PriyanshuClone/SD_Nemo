using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Shift_BL : IShift_BL
    {

        private readonly IShift_DL _Shift_DL;
        private readonly IMapper _mapper;


        public Shift_BL(IShift_DL Shift_DL, IMapper mapper)
        {
            _Shift_DL = Shift_DL;
            _mapper = mapper;
        }

        //public async Task<ShiftResponseDto> CreateShift(ShiftDto obj_ShiftDto)
        //{
        //    var shift = _mapper.Map<Shift>(obj_ShiftDto);
        //    // Auto-calc WorkDuration
        //    if (shift.EndTime > shift.StartTime)
        //        shift.WorkDuration = shift.EndTime - shift.StartTime;
        //    else
        //        shift.WorkDuration = (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime;
        //    var result = await _Shift_DL.CreateShift(shift);
        //    ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
        //    if (result != null)
        //    {
        //        shiftResponseDto.IsSuccessfulBonusRule = true;
        //    }
        //    else
        //    {
        //        shiftResponseDto.Errors = new List<string>();
        //    }
        //    return shiftResponseDto;

        //}

        public async Task<ShiftResponseDto> CreateShift(ShiftDto obj_ShiftDto)
        {
            var shift = _mapper.Map<Shift>(obj_ShiftDto);

            if (shift.EndTime > shift.StartTime)
                shift.WorkDuration = shift.EndTime - shift.StartTime;
            else
                shift.WorkDuration = (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime;

            var result = await _Shift_DL.CreateShift(shift);

            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();

            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;

                if (obj_ShiftDto.WeeklyOffs != null && obj_ShiftDto.WeeklyOffs.Any())
                {
                    foreach (var weeklyOffDto in obj_ShiftDto.WeeklyOffs)
                    {
                        var weeklyOff = new ShiftWeeklyoff
                        {
                            ShiftWeeklyoffId = Guid.NewGuid(),
                            ShiftID = result.ShiftID, 
                            WeeklyOffDay = weeklyOffDto.WeeklyOffDay
                        };

                        await _Shift_DL.CreateShiftWeeklyOff(weeklyOff);
                    }
                }
            }
            else
            {
                shiftResponseDto.Errors = new List<string> { "Failed to create shift" };
            }

            return shiftResponseDto;
        }



        public async Task<ShiftReportDto> GetShiftReportByBranchAsync(Guid branchId)
        {
            return await _Shift_DL.GetShiftReportByBranchAsync(branchId);
        }
        public List<ShiftDto> ShiftList()
        {
            List<Shift> shiftfromdb = _Shift_DL.ShiftList();
            List<ShiftDto> shiftDtos = _mapper.Map<List<ShiftDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<ShiftDto> ShiftById(Guid ShiftID)
        {
            var shiftfromdb = await _Shift_DL.ShiftById(ShiftID);
            if (shiftfromdb == null)
                return null;

            var shiftDto = _mapper.Map<ShiftDto>(shiftfromdb);

            // Map WeeklyOffs if Shift has navigation property
            shiftDto.WeeklyOffs = shiftfromdb.ShiftWeeklyoffs
         .Select(wo => new ShiftWeeklyoffDto
         {
             ShiftWeeklyoffId = wo.ShiftWeeklyoffId,
             ShiftID = wo.ShiftID,
             WeeklyOffDay = wo.WeeklyOffDay
         })
         .ToList();

            //ShiftDto shiftDtos = _mapper.Map<ShiftDto>(shiftfromdb);
            return shiftDto;
        }



        //public async Task<ShiftResponseDto> ShiftUpdate(ShiftDto shiftDto)
        //{
        //    Shift shift = _mapper.Map<Shift>(shiftDto);

        //    var result = await _Shift_DL.ShiftUpdate(shift);
        //    ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
        //    if (result != null)
        //    {
        //        shiftResponseDto.IsSuccessfulBonusRule = true;
        //    }
        //    else
        //    {
        //        shiftResponseDto.Errors = new List<string>();
        //    }
        //    return shiftResponseDto;
        //}

        public async Task<ShiftResponseDto> ShiftUpdate(ShiftDto shiftDto)
        {
            var shift = _mapper.Map<Shift>(shiftDto);

            if (shift.EndTime > shift.StartTime)
                shift.WorkDuration = shift.EndTime - shift.StartTime;
            else
                shift.WorkDuration = (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime;

            var result = await _Shift_DL.ShiftUpdate(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();

            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;

                // Handle WeeklyOffs update - first delete existing, then create new
                if (shiftDto.WeeklyOffs != null && shiftDto.WeeklyOffs.Any())
                {
                    // Delete existing weekly offs for this shift
                    await _Shift_DL.DeleteShiftWeeklyOffsByShiftId(result.ShiftID);

                    // Create new weekly offs
                    foreach (var weeklyOffDto in shiftDto.WeeklyOffs)
                    {
                        var weeklyOff = new ShiftWeeklyoff
                        {
                            ShiftWeeklyoffId = Guid.NewGuid(),
                            ShiftID = result.ShiftID,
                            WeeklyOffDay = weeklyOffDto.WeeklyOffDay
                        };
                        await _Shift_DL.CreateShiftWeeklyOff(weeklyOff);
                    }
                }
            }
            else
            {
                shiftResponseDto.Errors = new List<string> { "Failed to update shift" };
            }

            return shiftResponseDto;
        }






        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var shiftToDelet = await _Shift_DL.DeleteShift(ShiftID);
            return shiftToDelet != null;
        }

        //ShiftAllocation.......................x...................................x........................x........................x.......................x


        public async Task<ShiftResponseDto> CreateShiftAllocation(ShiftAllocationDto obj_ShiftDto)
        {
            var shift = _mapper.Map<ShiftAllocation>(obj_ShiftDto);
            var result = await _Shift_DL.CreateShiftAllocation(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }


        public async Task<List<ShiftEmployeeReportDto>> GetShiftEmployeesAsync(Guid? shiftId)
        {
            return await _Shift_DL.GetShiftEmployeesAsync(shiftId);
        }

        public async Task<List<ShiftAllocationEmployeeStatusDto>> GetShiftAllocationEmployeesAsync(
            Guid branchId,
            Guid? departmentId,
            Guid? designationId,
            string status)
        {
            var normalizedStatus = string.IsNullOrWhiteSpace(status)
                ? "allocated"
                : status.Trim().ToLowerInvariant();

            if (normalizedStatus != "allocated" && normalizedStatus != "unallocated")
            {
                normalizedStatus = "allocated";
            }

            return await _Shift_DL.GetShiftAllocationEmployeesAsync(
                branchId,
                departmentId,
                designationId,
                normalizedStatus);
        }
        private const int DefaultShiftAllocationPageSize = 50;
        private const int MaxShiftAllocationPageSize = 200;

        public async Task<PagedResult<ShiftAllocationResponseDto>> ShiftAllocationListAsync(
            Guid? branchId,
            Guid? employeeId,
            DateTime? effectiveFrom,
            DateTime? effectiveTo,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? DefaultShiftAllocationPageSize : pageSize;
            pageSize = Math.Min(pageSize, MaxShiftAllocationPageSize);

            var (allocations, totalCount) = await _Shift_DL.ShiftAllocationListAsync(
                branchId,
                employeeId,
                effectiveFrom,
                effectiveTo,
                pageNumber,
                pageSize,
                cancellationToken);

            var shiftDtos = _mapper.Map<List<ShiftAllocationResponseDto>>(allocations);

            return new PagedResult<ShiftAllocationResponseDto>
            {
                Items = shiftDtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ShiftAllocationResponseDto> ShiftAllocationById(Guid ShiftAllocationID)
        {
            var shiftfromdb = await _Shift_DL.ShiftAllocationById(ShiftAllocationID);
            ShiftAllocationResponseDto shiftAllocationDto = _mapper.Map<ShiftAllocationResponseDto>(shiftfromdb);
            return shiftAllocationDto;
        }



        public async Task<ShiftResponseDto> ShiftAllocationUpdate(ShiftAllocationDto shiftDto)
        {
            ShiftAllocation shift = _mapper.Map<ShiftAllocation>(shiftDto);

            var result = await _Shift_DL.ShiftAllocationUpdate(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteShiftAllocation(Guid ShiftAllocationID)
        {
            var shiftToDelet = await _Shift_DL.DeleteShiftAllocation(ShiftAllocationID);
            return shiftToDelet != null;
        }



        //ShiftChange.......................x...................................x........................x........................x.......................x


        public async Task<ShiftResponseDto> CreateShiftChange(ShiftChangeAndSwapDto obj_ShiftDto)
        {
            var shift = _mapper.Map<ShiftChangeAndSwap>(obj_ShiftDto);
            var result = await _Shift_DL.CreateShiftChange(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public List<ShiftChangeAndSwapResponseDto> ShiftChangeList(Guid EmployeeID)
        {
            List<ShiftChangeAndSwap> shiftfromdb = _Shift_DL.ShiftChangeList(EmployeeID);
            List<ShiftChangeAndSwapResponseDto> shiftDtos = _mapper.Map<List<ShiftChangeAndSwapResponseDto>>(shiftfromdb);
            return shiftDtos;
        }
        public List<ShiftChangeAndSwapResponseDto> ShiftChangesManagerList(Guid EmployeeID)
        {
            List<ShiftChangeAndSwap> shiftfromdb = _Shift_DL.ShiftChangesManagerList(EmployeeID);
            List<ShiftChangeAndSwapResponseDto> shiftDtos = _mapper.Map<List<ShiftChangeAndSwapResponseDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<ShiftChangeAndSwapResponseDto> ShiftChangeById(Guid shiftID)
        {
            var shiftfromdb = await _Shift_DL.ShiftChangeById(shiftID);
            ShiftChangeAndSwapResponseDto shiftDtos = _mapper.Map<ShiftChangeAndSwapResponseDto>(shiftfromdb);
            return shiftDtos;
        }



        //public async Task<ShiftResponseDto> ShiftChangeUpdate(ShiftChangeAndSwapDto shiftDto)
        //{
        //    ShiftChangeAndSwap shift = _mapper.Map<ShiftChangeAndSwap>(shiftDto);

        //    var result = await _Shift_DL.ShiftChangeUpdate(shift);
        //    ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
        //    if (result != null)
        //    {
        //        shiftResponseDto.IsSuccessfulBonusRule = true;
        //    }
        //    else
        //    {
        //        shiftResponseDto.Errors = new List<string>();
        //    }
        //    return shiftResponseDto;
        //}


        public async Task<ShiftResponseDto> ShiftChangeUpdate(ShiftChangeAndSwapDto shiftDto)
        {
            ShiftChangeAndSwap shift = _mapper.Map<ShiftChangeAndSwap>(shiftDto);
            var result = await _Shift_DL.ShiftChangeUpdate(shift);

            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();

            if (result != null && shiftDto.Requeststatus == "Approved")
            {
                try
                {
                    // STEP 1: Get previous allocations first
                    ShiftAllocation lastRequestAllocation = null;
                    ShiftAllocation lastReplacedAllocation = null;

                    if (shiftDto.RequestEmployeeID.HasValue)
                        lastRequestAllocation = await _Shift_DL.GetLastShiftAllocationByEmployeeId(shiftDto.RequestEmployeeID.Value);

                    if (shiftDto.ReplacedEmployeeID.HasValue)
                        lastReplacedAllocation = await _Shift_DL.GetLastShiftAllocationByEmployeeId(shiftDto.ReplacedEmployeeID.Value);

                    // STEP 2: Build new allocations
                    var allocationsToInsert = new List<ShiftAllocation>();

                    if (shiftDto.RequestEmployeeID.HasValue)
                    {
                        allocationsToInsert.Add(new ShiftAllocation
                        {
                            ShiftAllocationID = Guid.NewGuid(),
                            EmployeeId = shiftDto.RequestEmployeeID.Value,
                            ShiftID = shiftDto.RequestShiftID,
                            EffectiveDate = shiftDto.RequestDate ?? DateTime.Now,
                            Status = 1
                        });
                    }

                    if (shiftDto.ReplacedEmployeeID.HasValue)
                    {
                        allocationsToInsert.Add(new ShiftAllocation
                        {
                            ShiftAllocationID = Guid.NewGuid(),
                            EmployeeId = shiftDto.ReplacedEmployeeID.Value,
                            ShiftID = shiftDto.CurrentShiftID,
                            EffectiveDate = shiftDto.RequestDate ?? DateTime.Now,
                            Status = 1
                        });
                    }

                    // STEP 3: If ToDate exists → restore previous allocations
                    if (shiftDto.ToDate.HasValue)
                    {
                        var nextEffectiveDate = shiftDto.ToDate.Value.AddDays(1);

                        if (lastRequestAllocation != null)
                        {
                            allocationsToInsert.Add(new ShiftAllocation
                            {
                                ShiftAllocationID = Guid.NewGuid(),
                                EmployeeId = lastRequestAllocation.EmployeeId,
                                ShiftID = lastRequestAllocation.ShiftID,
                                EffectiveDate = nextEffectiveDate,
                                Status = 1
                            });
                        }

                        if (lastReplacedAllocation != null)
                        {
                            allocationsToInsert.Add(new ShiftAllocation
                            {
                                ShiftAllocationID = Guid.NewGuid(),
                                EmployeeId = lastReplacedAllocation.EmployeeId,
                                ShiftID = lastReplacedAllocation.ShiftID,
                                EffectiveDate = nextEffectiveDate,
                                Status = 1
                            });
                        }
                    }

                    // STEP 4: Save all allocations in one transaction
                    if (allocationsToInsert.Any())
                        await _Shift_DL.InsertShiftAllocationsWithTransactionAsync(allocationsToInsert);

                    shiftResponseDto.IsSuccessfulBonusRule = true;
                }
                catch (Exception ex)
                {
                    shiftResponseDto.Errors = new List<string> { ex.Message };
                }
            }
            else
            {
                shiftResponseDto.Errors = new List<string> { "Shift change not approved or update failed." };
            }

            return shiftResponseDto;
        }



        public async Task<ShiftAllocationResponseDto> GetLastShiftAllocationWithDetails(Guid employeeId)
        {
            var allocation = await _Shift_DL.GetLastShiftAllocationByEmployeeId(employeeId);

            if (allocation == null)
                return null;

            return new ShiftAllocationResponseDto
            {
                ShiftAllocationID = allocation.ShiftAllocationID,
                EmployeeId = allocation.EmployeeId,
                ShiftID = allocation.ShiftID,
                EffectiveDate = allocation.EffectiveDate,
                Status = allocation.Status,
                Shift = allocation.Shift,
            };
        }


        public async Task<bool> DeleteShiftChange(Guid ShiftChangeID)
        {
            var shiftToDelet = await _Shift_DL.DeleteShiftChange(ShiftChangeID);
            return shiftToDelet != null;
        }


        //Branchovertime.................x.....................................x.................................x.....................................x.........................x


        public async Task<ShiftResponseDto> CreateBranchOverTimeSetting(BranchOvertimeSettingDto obj_ShiftDto)
        {
            var shift = _mapper.Map<BranchOvertimeSetting>(obj_ShiftDto);
            var result = await _Shift_DL.CreateBranchOverTimeSetting(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public List<BranchOvertimeSettingDto> BranchOverTimeSettingList(Guid BranchID)
        {
            List<BranchOvertimeSetting> shiftfromdb = _Shift_DL.BranchOverTimeSettingList(BranchID);
            List<BranchOvertimeSettingDto> shiftDtos = _mapper.Map<List<BranchOvertimeSettingDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<BranchOvertimeSettingDto> BranchOverTimeSettingById(Guid BranchOvertimeSettingID)
        {
            var shiftfromdb = await _Shift_DL.BranchOverTimeSettingById(BranchOvertimeSettingID);
            BranchOvertimeSettingDto shiftDtos = _mapper.Map<BranchOvertimeSettingDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> BranchOverTimeSettingUpdate(BranchOvertimeSettingDto shiftDto)
        {
            BranchOvertimeSetting branchOvertimeSetting = _mapper.Map<BranchOvertimeSetting>(shiftDto);

            var result = await _Shift_DL.BranchOverTimeSettingUpdate(branchOvertimeSetting);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID)
        {
            var shiftToDelet = await _Shift_DL.DeleteBranchOverTimeSetting(BranchOvertimeSettingID);
            return shiftToDelet != null;
        }



        //EmployeeAttendenceSetup.................x.....................................x.................................x.....................................x.........................x


        public async Task<ShiftResponseDto> CreateEmployeeAttendanceSetup(EmployeeAttendanceSetupDto obj_ShiftDto)
        {
            var shift = _mapper.Map<EmployeeAttendanceSetup>(obj_ShiftDto);
            var result = await _Shift_DL.CreateEmployeeAttendanceSetup(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public async Task BulkInsertAsync(IEnumerable<ShiftAllocationDto> allocationDtos)
        {
            var entities = _mapper.Map<IEnumerable<ShiftAllocation>>(allocationDtos);
            await _Shift_DL.BulkInsertAsync(entities);
        }

        public List<EmployeeAttendanceSetupDto> EmployeeAttendanceSetupList(Guid EmployeeID)
        {
            List<EmployeeAttendanceSetup> shiftfromdb = _Shift_DL.EmployeeAttendanceSetupList(EmployeeID);
            List<EmployeeAttendanceSetupDto> shiftDtos = _mapper.Map<List<EmployeeAttendanceSetupDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<EmployeeAttendanceSetupDto> EmployeeAttendanceSetupById(Guid EmployeeAttendanceSetupID)
        {
            var shiftfromdb = await _Shift_DL.EmployeeAttendanceSetupById(EmployeeAttendanceSetupID);
            EmployeeAttendanceSetupDto shiftDtos = _mapper.Map<EmployeeAttendanceSetupDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> EmployeeAttendanceSetupUpdate(EmployeeAttendanceSetupDto shiftDto)
        {
            EmployeeAttendanceSetup branchOvertimeSetting = _mapper.Map<EmployeeAttendanceSetup>(shiftDto);

            var result = await _Shift_DL.EmployeeAttendanceSetupUpdate(branchOvertimeSetting);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteEmployeeAttendanceSetup(Guid EmployeeAttendanceSetupID)
        {
            var shiftToDelet = await _Shift_DL.DeleteEmployeeAttendanceSetup(EmployeeAttendanceSetupID);
            return shiftToDelet != null;
        }


        //OverTimeEmployee.................x.....................................x.................................x.....................................x.........................x


        public async Task<ShiftResponseDto> CreateOvertimeDailyDetail(OvertimeDailyDetailDto obj_ShiftDto)
        {
            var shift = _mapper.Map<OvertimeDailyDetail>(obj_ShiftDto);
            var result = await _Shift_DL.CreateOvertimeDailyDetail(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public List<OvertimeDailyDetailDto> OvertimeDailyDetailList()
        {
            List<OvertimeDailyDetail> shiftfromdb = _Shift_DL.OvertimeDailyDetailList();
            List<OvertimeDailyDetailDto> shiftDtos = _mapper.Map<List<OvertimeDailyDetailDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<OvertimeDailyDetailDto> OvertimeDailyDetailListById(Guid OvertimeDailyDetailID)
        {
            var shiftfromdb = await _Shift_DL.OvertimeDailyDetailListById(OvertimeDailyDetailID);
            OvertimeDailyDetailDto shiftDtos = _mapper.Map<OvertimeDailyDetailDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> OvertimeDailyDetailUpdate(OvertimeDailyDetailDto shiftDto)
        {
            OvertimeDailyDetail branchOvertimeSetting = _mapper.Map<OvertimeDailyDetail>(shiftDto);

            var result = await _Shift_DL.OvertimeDailyDetailUpdate(branchOvertimeSetting);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteOvertimeDailyDetail(Guid OvertimeDailyDetailID)
        {
            var shiftToDelet = await _Shift_DL.DeleteOvertimeDailyDetail(OvertimeDailyDetailID);
            return shiftToDelet != null;
        }
        public async Task<List<OvertimeDailyDetail>> GetManagerOvertimeAsync(Guid managerId)
        {
            return await _Shift_DL.GetOvertimeByManagerIdAsync(managerId);
        }




        public async Task<bool> UpdateOvertimeRequestAsync(OvertimeApprovalUpdateDto dto)
        {
            return await _Shift_DL.UpdateOvertimeRequestAsync(dto);
        }


        //OverTimeMonthlyDetail.................x.....................................x.................................x.....................................x.........................x


        public async Task<ShiftResponseDto> CreateOvertimeMonthlyDetail(OverTimeMonthlyDetailDto obj_ShiftDto)
        {
            var shift = _mapper.Map<OverTimeMonthlyDetail>(obj_ShiftDto);
            var result = await _Shift_DL.CreateOvertimeMonthlyDetail(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public List<OverTimeMonthlyDetailDto> OvertimeMonthlyList()
        {
            List<OverTimeMonthlyDetail> shiftfromdb = _Shift_DL.OvertimeMonthlyList();
            List<OverTimeMonthlyDetailDto> shiftDtos = _mapper.Map<List<OverTimeMonthlyDetailDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<OverTimeMonthlyDetailDto> OvertimeMonthlyDetailListById(Guid OverTimeMonthlyDetailID)
        {
            var shiftfromdb = await _Shift_DL.OvertimeMonthlyDetailListById(OverTimeMonthlyDetailID);
            OverTimeMonthlyDetailDto shiftDtos = _mapper.Map<OverTimeMonthlyDetailDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> OvertimeMonthlyDetailUpdate(OverTimeMonthlyDetailDto shiftDto)
        {
            OverTimeMonthlyDetail branchOvertimeSetting = _mapper.Map<OverTimeMonthlyDetail>(shiftDto);

            var result = await _Shift_DL.OvertimeMonthlyDetailUpdate(branchOvertimeSetting);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteOvertimeMonthlyDetail(Guid OverTimeMonthlyDetailID)
        {
            var shiftToDelet = await _Shift_DL.DeleteOvertimeMonthlyDetail(OverTimeMonthlyDetailID);
            return shiftToDelet != null;
        }

        public async Task<List<OvertimeMonthlyDetailModelDto>> GetMonthlyOvertimeAsync(Guid branchId, int month, int year)
        {
            return await _Shift_DL.GetMonthlyOvertimeAsync(branchId, month, year);
        }

        public async Task BulkInsertOvertimeAsync(OvertimeBulkInsertRequestDto request)
        {
            await _Shift_DL.BulkInsertOvertimeAsync(request);
        }

        public async Task<List<OvertimeMonthlyDetailModelDto>> GetOvertimeReportAsync(Guid branchId, string month, string year)
        {
            return await _Shift_DL.GetOvertimeReportAsync(branchId, month, year);
        }

        public async Task<bool> DeleteOvertimeDataAsync(Guid employeeId, string month, string year)
        {
            return await _Shift_DL.DeleteOvertimeDataAsync(employeeId, month, year);
        }

        //WeeklyOfBranch......................x.................................x.............................x.........................................x..............................................x

        public async Task<ShiftResponseDto> CreateBranchWeeklyOf(BranchWeeklyoffDto obj_ShiftDto)
        {
            var shift = _mapper.Map<BranchWeeklyoff>(obj_ShiftDto);
            // Auto-calc WorkDuration
           
            var result = await _Shift_DL.CreateBranchWeeklyOf(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }
      
        public List<BranchWeeklyoffDto> BranchWeeklyOfList()
        {
            List<BranchWeeklyoff> shiftfromdb = _Shift_DL.BranchWeeklyOfList();
            List<BranchWeeklyoffDto> shiftDtos = _mapper.Map<List<BranchWeeklyoffDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<BranchWeeklyoffDto> BranchWeeklyOfById(Guid BranchWeeklyoffId)
        {
            var shiftfromdb = await _Shift_DL.BranchWeeklyOfById(BranchWeeklyoffId);
            BranchWeeklyoffDto shiftDtos = _mapper.Map<BranchWeeklyoffDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> BranchWeeklyOfUpdate(BranchWeeklyoffDto shiftDto)
        {
            BranchWeeklyoff shift = _mapper.Map<BranchWeeklyoff>(shiftDto);

            var result = await _Shift_DL.BranchWeeklyOfUpdate(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteBranchWeeklyOf(Guid BranchWeeklyoffId)
        {
            var shiftToDelet = await _Shift_DL.DeleteBranchWeeklyOf(BranchWeeklyoffId);
            return shiftToDelet != null;
        }


    }
}
