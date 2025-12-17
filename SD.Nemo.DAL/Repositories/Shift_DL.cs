using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Twilio.TwiML.Messaging;

namespace SD.Nemo.DAL.Repositories
{
    public class Shift_DL : IShift_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Shift_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<Shift> CreateShift(Shift shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public async Task<ShiftWeeklyoff> CreateShiftWeeklyOff(ShiftWeeklyoff weeklyOff)
        {
            _SD_NemoDbContext.ShiftWeeklyoffs.Add(weeklyOff);
            await _SD_NemoDbContext.SaveChangesAsync();
            return weeklyOff;
        }

        public async Task<ShiftReportDto> GetShiftReportByBranchAsync(Guid branchId)
        {
            var branch = await _SD_NemoDbContext.CompanyBranches
                .Include(b => b.Shifts)
                .FirstOrDefaultAsync(b => b.Id == branchId);

            if (branch == null)
                return null;

            return new ShiftReportDto
            {
                BranchId = branch.Id,
                BranchName = branch.CompanyBranchName,
                TotalShifts = branch.Shifts.Count,
                Shifts = branch.Shifts.Select(s => new Shift
                {
                    ShiftID = s.ShiftID,
                    ShiftName = s.ShiftName,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime
                }).ToList()
            };
        }

        public List<Shift> ShiftList()
        {
            var result = _SD_NemoDbContext;
            return result.Shifts
                .Include(s => s.ShiftAllocations)
                .ToList();
        }

        public async Task<Shift> ShiftById(Guid ShiftID)
        {

            var shiftMaster = await _SD_NemoDbContext.Shifts
            .Include(s => s.ShiftWeeklyoffs)  // Include WeeklyOffs navigation property
        .FirstOrDefaultAsync(s => s.ShiftID == ShiftID);

            return shiftMaster;

        }

        public async Task<Shift> ShiftUpdate(Shift shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task DeleteShiftWeeklyOffsByShiftId(Guid shiftId)
        {
            var weeklyOffs = await _SD_NemoDbContext.ShiftWeeklyoffs
                .Where(swo => swo.ShiftID == shiftId)
                .ToListAsync();

            if (weeklyOffs.Any())
            {
                _SD_NemoDbContext.ShiftWeeklyoffs.RemoveRange(weeklyOffs);
                await _SD_NemoDbContext.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var shift = await _SD_NemoDbContext.Shifts.FirstOrDefaultAsync(x => x.ShiftID == ShiftID);
            var result = _SD_NemoDbContext.Shifts.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //shiftAllocation..............x...................................x....................................x.................................x...........................x

        public async Task<ShiftAllocation> CreateShiftAllocation(ShiftAllocation shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }


        //public async Task<ShiftEmployeeReportDto> GetShiftEmployeesAsync(Guid shiftId)
        //{
        //    var shiftData = await _SD_NemoDbContext.Shifts
        //        .Where(s => s.ShiftID == shiftId)
        //        .Select(s => new ShiftEmployeeReportDto
        //        {
        //            ShiftId = s.ShiftID,
        //            ShiftName = s.ShiftName,
        //            StartTime = s.StartTime,
        //            EndTime = s.EndTime,
        //            ShiftStartDays =s.ShiftStartDays,
        //            ShiftEndDays =s.ShiftEndDays,
        //            NoOFEmployeesInShift = s.NoOFEmployeesInShift,
        //            Employees = s.ShiftAllocations
        //                .Select(sa => new EmployeeBasicDetail
        //                {
        //                    EmployeeId = sa.EmployeeBasicDetail.EmployeeId,
        //                    EmployeeCode = sa.EmployeeBasicDetail.EmployeeCode,
        //                    EmployeeFirstName = sa.EmployeeBasicDetail.EmployeeFirstName,
        //                    EmployeeLastName = sa.EmployeeBasicDetail.EmployeeLastName,
        //                    Department = sa.EmployeeBasicDetail.Department,
        //                    Designation = sa.EmployeeBasicDetail.Designation
        //                }).ToList(),
        //            TotalEmployees = s.ShiftAllocations.Count
        //        })
        //        .FirstOrDefaultAsync();

        //    return shiftData;
        //}

        public async Task<List<ShiftEmployeeReportDto>> GetShiftEmployeesAsync(Guid? shiftId)
        {
            var query = _SD_NemoDbContext.Shifts
                .Where(s => !shiftId.HasValue || s.ShiftID == shiftId.Value) // If shiftId is null, ignore filter
                .Select(s => new ShiftEmployeeReportDto
                {
                    ShiftId = s.ShiftID,
                    BranchID = s.CompanyBranchId,
                    ShiftName = s.ShiftName,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    ShiftStartDays = s.ShiftStartDays,
                    ShiftEndDays = s.ShiftEndDays,
                    NoOFEmployeesInShift = s.NoOFEmployeesInShift,
                    Employees = s.ShiftAllocations
                        .Select(sa => new EmployeeBasicDetail
                        {
                            EmployeeId = sa.EmployeeBasicDetail.EmployeeId,
                            EmployeeCode = sa.EmployeeBasicDetail.EmployeeCode,
                            EmployeeFirstName = sa.EmployeeBasicDetail.EmployeeFirstName,
                            EmployeeLastName = sa.EmployeeBasicDetail.EmployeeLastName,
                            Department = sa.EmployeeBasicDetail.Department,
                            Designation = sa.EmployeeBasicDetail.Designation
                        }).ToList(),
                    TotalEmployees = s.ShiftAllocations.Count
                });

            return await query.ToListAsync(); // Always return list (even if one item)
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

            var isAllocatedRequest = normalizedStatus == "allocated";

            if (isAllocatedRequest)
            {
                // Push grouping to the database so only the latest allocation per employee is materialized
                var latestAllocations = await _SD_NemoDbContext.ShiftAllocations
                    .AsNoTracking()
                    .Where(sa => sa.EmployeeId.HasValue)
                    .Where(sa =>
                        sa.EmployeeBasicDetail != null &&
                        sa.EmployeeBasicDetail.CompanyBranchId == branchId)
                    .Where(sa => !departmentId.HasValue || sa.EmployeeBasicDetail!.DepartmentId == departmentId.Value)
                    .Where(sa => !designationId.HasValue || sa.EmployeeBasicDetail!.DesignationId == designationId.Value)
                    .GroupBy(sa => sa.EmployeeId!.Value)
                    .Select(g => g
                        .OrderByDescending(sa => sa.EffectiveDate)
                        .ThenByDescending(sa => sa.CreatedDate)
                        .Select(sa => new ShiftAllocationEmployeeStatusDto
                        {
                            EmployeeId = sa.EmployeeId!.Value,
                            EmployeeCode = sa.EmployeeBasicDetail!.EmployeeCode,
                            EmployeeName = BuildEmployeeFullName(sa.EmployeeBasicDetail),
                            DepartmentId = sa.EmployeeBasicDetail!.DepartmentId,
                            DepartmentName = sa.EmployeeBasicDetail!.Department!.DepartmentName,
                            DesignationId = sa.EmployeeBasicDetail!.DesignationId,
                            DesignationName = sa.EmployeeBasicDetail!.Designation!.DesignationName,
                            CompanyBranchId = sa.EmployeeBasicDetail!.CompanyBranchId,
                            ShiftAllocationId = sa.ShiftAllocationID,
                            ShiftId = sa.ShiftID,
                            ShiftName = sa.Shift!.ShiftName,
                            EffectiveDate = sa.EffectiveDate,
                            AllocationStatus = "allocated"
                        })
                        .FirstOrDefault())
                    .ToListAsync();

                return latestAllocations.Where(x => x != null).ToList()!;
            }

            var employeeQuery = _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(e => e.CompanyBranchId == branchId)
                .Where(e => e.Status == 1);

            if (departmentId.HasValue)
            {
                employeeQuery = employeeQuery.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (designationId.HasValue)
            {
                employeeQuery = employeeQuery.Where(e => e.DesignationId == designationId.Value);
            }

            employeeQuery = employeeQuery.Where(e => !_SD_NemoDbContext.ShiftAllocations
                .Any(sa => sa.EmployeeId == e.EmployeeId && sa.EmployeeBasicDetail != null));

            var employees = await employeeQuery.ToListAsync();

            return employees.Select(e => new ShiftAllocationEmployeeStatusDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                EmployeeName = BuildEmployeeFullName(e),
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.DepartmentName,
                DesignationId = e.DesignationId,
                DesignationName = e.Designation?.DesignationName,
                CompanyBranchId = e.CompanyBranchId,
                AllocationStatus = "unallocated"
            }).ToList();
        }

        private static string BuildEmployeeFullName(EmployeeBasicDetail? employee)
        {
            if (employee == null)
            {
                return string.Empty;
            }

            var nameParts = new List<string>();

            if (!string.IsNullOrWhiteSpace(employee.EmployeeFirstName))
            {
                nameParts.Add(employee.EmployeeFirstName);
            }

            if (!string.IsNullOrWhiteSpace(employee.EmployeeMiddleName))
            {
                nameParts.Add(employee.EmployeeMiddleName);
            }

            if (!string.IsNullOrWhiteSpace(employee.EmployeeLastName))
            {
                nameParts.Add(employee.EmployeeLastName);
            }

            return string.Join(" ", nameParts);
        }

        public async Task<(List<ShiftAllocation> Items, int TotalCount)> ShiftAllocationListAsync(
            Guid? branchId,
            Guid? employeeId,
            DateTime? effectiveFrom,
            DateTime? effectiveTo,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = int.MaxValue;
            }

            var query = _SD_NemoDbContext.ShiftAllocations
                .AsNoTracking()
                .AsSplitQuery()
                .Include(e => e.EmployeeBasicDetail)
                .Include(s => s.Shift)
                .AsQueryable();

            if (employeeId.HasValue)
            {
                query = query.Where(sa => sa.EmployeeId == employeeId.Value);
            }

            if (branchId.HasValue)
            {
                query = query.Where(sa => sa.Shift != null && sa.Shift.CompanyBranchId == branchId.Value);
            }

            if (effectiveFrom.HasValue)
            {
                var fromDate = effectiveFrom.Value.Date;
                query = query.Where(sa => sa.EffectiveDate >= fromDate);
            }

            if (effectiveTo.HasValue)
            {
                var toDateInclusive = effectiveTo.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(sa => sa.EffectiveDate <= toDateInclusive);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(sa => sa.EffectiveDate)
                .ThenByDescending(sa => sa.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<ShiftAllocation> ShiftAllocationById(Guid ShiftID)
        {

            var shiftMaster = await _SD_NemoDbContext.ShiftAllocations
                .Include(e => e.EmployeeBasicDetail).Include(s => s.Shift)
             .FirstOrDefaultAsync(x => x.ShiftAllocationID == ShiftID);
            return shiftMaster;

        }





        public async Task<ShiftAllocation> ShiftAllocationUpdate(ShiftAllocation shiftAllocation)
        {
            _SD_NemoDbContext.Entry(shiftAllocation).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shiftAllocation;
        }

        public async Task<bool> DeleteShiftAllocation(Guid ShiftID)
        {
            var shift = await _SD_NemoDbContext.ShiftAllocations.FirstOrDefaultAsync(x => x.ShiftAllocationID == ShiftID);
            var result = _SD_NemoDbContext.ShiftAllocations.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        //shiftChange..............x...................................x....................................x.................................x...........................x

        public async Task<ShiftChangeAndSwap> CreateShiftChange(ShiftChangeAndSwap shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        //public List<ShiftChangeAndSwap> ShiftChangeList(Guid EmployeeID)
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.ShiftChangeAndSwaps
        //         .Include(s => s.CurrentShift).Include(s => s.RequestShiftID)
        //                        .Include(s => s.RequestShiftID)
        //        .Where(x => x.RequestEmployeeID == EmployeeID)
        //        .ToList();
        //}




        public List<ShiftChangeAndSwap> ShiftChangeList(Guid employeeId)
        {
            var result = (from sc in _SD_NemoDbContext.ShiftChangeAndSwaps

                              // Left join with CurrentShift
                          join cs in _SD_NemoDbContext.Shifts
                              on sc.CurrentShiftID equals cs.ShiftID into csGroup
                          from cs in csGroup.DefaultIfEmpty()

                              // Left join with RequestShift
                          join rs in _SD_NemoDbContext.Shifts
                              on sc.RequestShiftID equals rs.ShiftID into rsGroup
                          from rs in rsGroup.DefaultIfEmpty()

                              // Left join with RequestEmployee
                          join re in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.RequestEmployeeID equals re.EmployeeId into reGroup
                          from re in reGroup.DefaultIfEmpty()

                              // Left join with ReplacedEmployee
                          join rpe in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.ReplacedEmployeeID equals rpe.EmployeeId into rpeGroup
                          from rpe in rpeGroup.DefaultIfEmpty()

                              // Left join with ApprovedByEmployee
                          join abe in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.ApprovedByEmployeeID equals abe.EmployeeId into abeGroup
                          from abe in abeGroup.DefaultIfEmpty()

                          where sc.RequestEmployeeID == employeeId

                          select new ShiftChangeAndSwap
                          {
                              ShiftChangeAndSwapId = sc.ShiftChangeAndSwapId,
                              ApprovelDate = sc.ApprovelDate,
                              RequestDate = sc.RequestDate,
                              ToDate = sc.ToDate,
                              Requeststatus = sc.Requeststatus,

                              RequestEmployeeID = sc.RequestEmployeeID,
                              RequestEmployee = re != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = re.EmployeeId,
                                  EmployeeFirstName = re.EmployeeFirstName,
                                  EmployeeLastName = re.EmployeeLastName,
                                  // add other fields if needed
                              } : null,

                              ReplacedEmployeeID = sc.ReplacedEmployeeID,
                              ReplacedEmployee = rpe != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = rpe.EmployeeId,
                                  EmployeeFirstName = re.EmployeeFirstName,
                                  EmployeeLastName = re.EmployeeLastName,
                              } : null,

                              CurrentShiftID = sc.CurrentShiftID,
                              CurrentShift = cs != null ? new Shift
                              {
                                  ShiftID = cs.ShiftID,
                                  ShiftName = cs.ShiftName
                                  // add other shift properties
                              } : null,

                              RequestShiftID = sc.RequestShiftID,
                              RequestShift = rs != null ? new Shift
                              {
                                  ShiftID = rs.ShiftID,
                                  ShiftName = rs.ShiftName
                              } : null,

                              ApprovedByEmployeeID = sc.ApprovedByEmployeeID,
                              ApprovedbyEmployee = abe != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = abe.EmployeeId,
                                  EmployeeFirstName = abe.EmployeeFirstName,
                                  EmployeeLastName = abe.EmployeeLastName,
                              } : null
                          }).ToList();

            return result;
        }

        public List<ShiftChangeAndSwap> ShiftChangesManagerList(Guid employeeId)
        {
            var result = (from sc in _SD_NemoDbContext.ShiftChangeAndSwaps

                              // Left join with CurrentShift
                          join cs in _SD_NemoDbContext.Shifts
                              on sc.CurrentShiftID equals cs.ShiftID into csGroup
                          from cs in csGroup.DefaultIfEmpty()

                              // Left join with RequestShift
                          join rs in _SD_NemoDbContext.Shifts
                              on sc.RequestShiftID equals rs.ShiftID into rsGroup
                          from rs in rsGroup.DefaultIfEmpty()

                              // Left join with RequestEmployee
                          join re in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.RequestEmployeeID equals re.EmployeeId into reGroup
                          from re in reGroup.DefaultIfEmpty()

                              // Left join with ReplacedEmployee
                          join rpe in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.ReplacedEmployeeID equals rpe.EmployeeId into rpeGroup
                          from rpe in rpeGroup.DefaultIfEmpty()

                              // Left join with ApprovedByEmployee
                          join abe in _SD_NemoDbContext.EmployeeBasicDetails
                              on sc.ApprovedByEmployeeID equals abe.EmployeeId into abeGroup
                          from abe in abeGroup.DefaultIfEmpty()

                          where sc.RequestEmployee.ManagerId == employeeId

                          select new ShiftChangeAndSwap
                          {
                              ShiftChangeAndSwapId = sc.ShiftChangeAndSwapId,
                              ApprovelDate = sc.ApprovelDate,
                              ToDate = sc.ToDate,
                              RequestDate = sc.RequestDate,
                              Requeststatus = sc.Requeststatus,

                              RequestEmployeeID = sc.RequestEmployeeID,
                              RequestEmployee = re != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = re.EmployeeId,
                                  EmployeeFirstName = re.EmployeeFirstName,
                                  EmployeeLastName = re.EmployeeLastName,
                                  // add other fields if needed
                              } : null,

                              ReplacedEmployeeID = sc.ReplacedEmployeeID,
                              ReplacedEmployee = rpe != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = rpe.EmployeeId,
                                  EmployeeFirstName = re.EmployeeFirstName,
                                  EmployeeLastName = re.EmployeeLastName,
                              } : null,

                              CurrentShiftID = sc.CurrentShiftID,
                              CurrentShift = cs != null ? new Shift
                              {
                                  ShiftID = cs.ShiftID,
                                  ShiftName = cs.ShiftName
                                  // add other shift properties
                              } : null,

                              RequestShiftID = sc.RequestShiftID,
                              RequestShift = rs != null ? new Shift
                              {
                                  ShiftID = rs.ShiftID,
                                  ShiftName = rs.ShiftName
                              } : null,

                              ApprovedByEmployeeID = sc.ApprovedByEmployeeID,
                              ApprovedbyEmployee = abe != null ? new EmployeeBasicDetail
                              {
                                  EmployeeId = abe.EmployeeId,
                                  EmployeeFirstName = abe.EmployeeFirstName,
                                  EmployeeLastName = abe.EmployeeLastName,
                              } : null
                          }).ToList();

            return result;
        }



        public async Task<ShiftChangeAndSwap?> ShiftChangeById(Guid shiftID)
        {
            var result = await (
                from sc in _SD_NemoDbContext.ShiftChangeAndSwaps
                join cs in _SD_NemoDbContext.Shifts
                    on sc.CurrentShiftID equals cs.ShiftID into csGroup
                from cs in csGroup.DefaultIfEmpty()

                join rs in _SD_NemoDbContext.Shifts
                    on sc.RequestShiftID equals rs.ShiftID into rsGroup
                from rs in rsGroup.DefaultIfEmpty()

                join re in _SD_NemoDbContext.EmployeeBasicDetails
                    on sc.RequestEmployeeID equals re.EmployeeId into reGroup
                from re in reGroup.DefaultIfEmpty()

                join rpe in _SD_NemoDbContext.EmployeeBasicDetails
                    on sc.ReplacedEmployeeID equals rpe.EmployeeId into rpeGroup
                from rpe in rpeGroup.DefaultIfEmpty()

                join abe in _SD_NemoDbContext.EmployeeBasicDetails
                    on sc.ApprovedByEmployeeID equals abe.EmployeeId into abeGroup
                from abe in abeGroup.DefaultIfEmpty()

                where sc.ShiftChangeAndSwapId == shiftID

                select new ShiftChangeAndSwap
                {
                    ShiftChangeAndSwapId = sc.ShiftChangeAndSwapId,
                    ApprovelDate = sc.ApprovelDate,
                    RequestDate = sc.RequestDate,
                    Requeststatus = sc.Requeststatus,

                    RequestEmployeeID = sc.RequestEmployeeID,
                    RequestEmployee = re != null ? new EmployeeBasicDetail
                    {
                        EmployeeId = re.EmployeeId,
                        EmployeeFirstName = re.EmployeeFirstName,
                        EmployeeLastName = re.EmployeeLastName,
                    } : null,

                    ReplacedEmployeeID = sc.ReplacedEmployeeID,
                    ReplacedEmployee = rpe != null ? new EmployeeBasicDetail
                    {
                        EmployeeId = rpe.EmployeeId,
                        EmployeeFirstName = rpe.EmployeeFirstName, // ⚠️ fixed bug: was using `re` instead of `rpe`
                        EmployeeLastName = rpe.EmployeeLastName,
                    } : null,

                    CurrentShiftID = sc.CurrentShiftID,
                    CurrentShift = cs != null ? new Shift
                    {
                        ShiftID = cs.ShiftID,
                        ShiftName = cs.ShiftName
                    } : null,

                    RequestShiftID = sc.RequestShiftID,
                    RequestShift = rs != null ? new Shift
                    {
                        ShiftID = rs.ShiftID,
                        ShiftName = rs.ShiftName
                    } : null,

                    ApprovedByEmployeeID = sc.ApprovedByEmployeeID,
                    ApprovedbyEmployee = abe != null ? new EmployeeBasicDetail
                    {
                        EmployeeId = abe.EmployeeId,
                        EmployeeFirstName = abe.EmployeeFirstName,
                        EmployeeLastName = abe.EmployeeLastName,
                    } : null
                }).FirstOrDefaultAsync();

            return result;
        }





        public async Task<ShiftChangeAndSwap> ShiftChangeUpdate(ShiftChangeAndSwap shiftChangeAndSwap)
        {
            _SD_NemoDbContext.Entry(shiftChangeAndSwap).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shiftChangeAndSwap;
        }


        public async Task<ShiftAllocation> GetLastShiftAllocationByEmployeeId(Guid employeeId)
        {
            var today = DateTime.Today;

            return await _SD_NemoDbContext.ShiftAllocations
                .AsNoTracking()
                .Include(sa => sa.Shift)
                .Where(sa => sa.EmployeeId == employeeId && sa.EffectiveDate.Date <= today)
                .OrderByDescending(sa => sa.EffectiveDate)
                .FirstOrDefaultAsync();
        }



        // Insert allocation
        public async Task InsertShiftAllocation(ShiftAllocation allocation)
        {
            _SD_NemoDbContext.ShiftAllocations.Add(allocation);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task InsertShiftAllocationsWithTransactionAsync(List<ShiftAllocation> allocations)
        {
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                _SD_NemoDbContext.ShiftAllocations.AddRange(allocations);
                await _SD_NemoDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteShiftChange(Guid ShiftChangeID)
        {
            var shift = await _SD_NemoDbContext.ShiftChangeAndSwaps.FirstOrDefaultAsync(x => x.ShiftChangeAndSwapId == ShiftChangeID);
            var result = _SD_NemoDbContext.ShiftChangeAndSwaps.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //branchOvertime..................x.....................................x............................................x............................................x


        public async Task<BranchOvertimeSetting> CreateBranchOverTimeSetting(BranchOvertimeSetting shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<BranchOvertimeSetting> BranchOverTimeSettingList(Guid BranchID)
        {
            var result = _SD_NemoDbContext;
            return result.BranchOvertimeSettings
                .Where(B => B.CompanyBranchId == BranchID)
                .ToList();
        }

        public async Task<BranchOvertimeSetting> BranchOverTimeSettingById(Guid BranchOvertimeSettingID)
        {

            var shiftMaster = await _SD_NemoDbContext.BranchOvertimeSettings.FindAsync(BranchOvertimeSettingID);

            return shiftMaster;

        }





        public async Task<BranchOvertimeSetting> BranchOverTimeSettingUpdate(BranchOvertimeSetting shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID)
        {
            var shift = await _SD_NemoDbContext.BranchOvertimeSettings.FirstOrDefaultAsync(x => x.BranchOvertimeSettingID == BranchOvertimeSettingID);
            var result = _SD_NemoDbContext.BranchOvertimeSettings.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //CreateEmployeeAttendanceSetup..................x.....................................x............................................x............................................x


        public async Task<EmployeeAttendanceSetup> CreateEmployeeAttendanceSetup(EmployeeAttendanceSetup shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public async Task BulkInsertAsync(IEnumerable<ShiftAllocation> allocations)
        {
            await _SD_NemoDbContext.ShiftAllocations.AddRangeAsync(allocations);
            await _SD_NemoDbContext.SaveChangesAsync();
        }
        public List<EmployeeAttendanceSetup> EmployeeAttendanceSetupList(Guid EmployeeID)
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeAttendanceSetups
               .Where(B => B.EmployeeID == EmployeeID)
                .ToList();
        }

        public async Task<EmployeeAttendanceSetup> EmployeeAttendanceSetupById(Guid EmployeeAttendanceSetupID)
        {

            var shiftMaster = await _SD_NemoDbContext.EmployeeAttendanceSetups.FindAsync(EmployeeAttendanceSetupID);

            return shiftMaster;

        }

        public async Task<EmployeeAttendanceSetup> EmployeeAttendanceSetupUpdate(EmployeeAttendanceSetup shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteEmployeeAttendanceSetup(Guid EmployeeAttendanceSetupID)
        {
            var shift = await _SD_NemoDbContext.EmployeeAttendanceSetups.FirstOrDefaultAsync(x => x.EmployeeAttendanceSetupID == EmployeeAttendanceSetupID);
            var result = _SD_NemoDbContext.EmployeeAttendanceSetups.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //OverTimeDailyDetail..................x.....................................x............................................x............................................x


        public async Task<OvertimeDailyDetail> CreateOvertimeDailyDetail(OvertimeDailyDetail shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<OvertimeDailyDetail> OvertimeDailyDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.OvertimeDailyDetails.ToList();
        }

        public async Task<OvertimeDailyDetail> OvertimeDailyDetailListById(Guid OvertimeDailyDetailID)
        {

            var shiftMaster = await _SD_NemoDbContext.OvertimeDailyDetails.FindAsync(OvertimeDailyDetailID);

            return shiftMaster;

        }

        public async Task<OvertimeDailyDetail> OvertimeDailyDetailUpdate(OvertimeDailyDetail shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteOvertimeDailyDetail(Guid OvertimeDailyDetailID)
        {
            var shift = await _SD_NemoDbContext.OvertimeDailyDetails.FirstOrDefaultAsync(x => x.OvertimeDailyDetailID == OvertimeDailyDetailID);
            var result = _SD_NemoDbContext.OvertimeDailyDetails.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<OvertimeDailyDetail>> GetOvertimeByManagerIdAsync(Guid managerId)
        {
            return await _SD_NemoDbContext.OvertimeDailyDetails
                .AsNoTracking()
                .Include(o => o.EmployeeBasicDetail)               // Employee info
                .Where(o => o.EmployeeBasicDetail.ManagerId == managerId)
                .ToListAsync();
        }


        public async Task<bool> UpdateOvertimeRequestAsync(OvertimeApprovalUpdateDto dto)
        {
            var overtime = await _SD_NemoDbContext.OvertimeDailyDetails
                .FirstOrDefaultAsync(o => o.OvertimeDailyDetailID == dto.OvertimeDailyDetailID
                                       && o.EmployeeID == dto.EmployeeID);

            if (overtime == null)
                return false;

            overtime.RequestStatus = dto.RequestStatus;
            overtime.ApprovedByEmployeeID = dto.ApprovedByEmployeeID;
            overtime.ApprovelDate = DateTime.UtcNow;

            _SD_NemoDbContext.OvertimeDailyDetails.Update(overtime);
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }



        //OverTimeMonthlyDetail..................x.....................................x............................................x............................................x


        public async Task<OverTimeMonthlyDetail> CreateOvertimeMonthlyDetail(OverTimeMonthlyDetail shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<OverTimeMonthlyDetail> OvertimeMonthlyList()
        {
            var result = _SD_NemoDbContext;
            return result.OverTimeMonthlyDetails.ToList();
        }

        public async Task<OverTimeMonthlyDetail> OvertimeMonthlyDetailListById(Guid OverTimeMonthlyDetailID)
        {

            var shiftMaster = await _SD_NemoDbContext.OverTimeMonthlyDetails.FindAsync(OverTimeMonthlyDetailID);

            return shiftMaster;

        }

        public async Task<OverTimeMonthlyDetail> OvertimeMonthlyDetailUpdate(OverTimeMonthlyDetail shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteOvertimeMonthlyDetail(Guid OverTimeMonthlyDetailID)
        {
            var shift = await _SD_NemoDbContext.OverTimeMonthlyDetails.FirstOrDefaultAsync(x => x.OverTimeMonthlyDetailID == OverTimeMonthlyDetailID);
            var result = _SD_NemoDbContext.OverTimeMonthlyDetails.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        public async Task<List<OvertimeMonthlyDetailModelDto>> GetMonthlyOvertimeAsync(Guid branchId, int month, int year)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            var fromUnix = new DateTimeOffset(startDate).ToUnixTimeSeconds();
            var toUnix = new DateTimeOffset(endDate).ToUnixTimeSeconds();


            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .Where(e => e.CompanyBranchId == branchId)
            .Join(_SD_NemoDbContext.EmployeeAttendanceSetups,
              e => e.EmployeeId,
              a => a.EmployeeID,
              (e, a) => new { Employee = e, Attendance = a })
            .Where(x => x.Attendance.OvertimeAllowed)  
            .Select(x => x.Employee)
                .ToListAsync();

            var results = new List<OvertimeMonthlyDetailModelDto>();

            foreach (var emp in employees)
            {
              

                var movements = await _SD_NemoDbContext.EmployeeMovements

                    .Where(m => m.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeId == emp.EmployeeId &&
                                m.MovementTimeUnix >= fromUnix &&
                                m.MovementTimeUnix <= toUnix)
                    .ToListAsync();

                var dailyOtList = new List<OvertimeDailyDetailModelDto>();

                // Group by Day
                var groupedByDay = movements.GroupBy(m => DateTimeOffset
                                                    .FromUnixTimeSeconds(m.MovementTimeUnix)
                                                    .UtcDateTime.Date);

                foreach (var group in groupedByDay)
                {
                    var checkIn = group
                        .Where(m => m.MovementType == "In")
                        .OrderBy(m => m.MovementTimeUnix)
                        .FirstOrDefault();

                    var checkOut = group
                        .Where(m => m.MovementType == "Out")
                        .OrderByDescending(m => m.MovementTimeUnix)
                        .FirstOrDefault();

                    if (checkIn == null || checkOut == null) continue;

                    var workedDuration = DateTimeOffset.FromUnixTimeSeconds(checkOut.MovementTimeUnix).UtcDateTime
                                         - DateTimeOffset.FromUnixTimeSeconds(checkIn.MovementTimeUnix).UtcDateTime;

                    // Get shift duration
                    // Get the shift allocation applicable for this specific day
                    var shiftAllocation = await _SD_NemoDbContext.ShiftAllocations
                        .AsNoTracking()
                        .Include(sa => sa.Shift)
                            .ThenInclude(s => s.ShiftWeeklyoffs)
                        .Where(sa => sa.EmployeeId == emp.EmployeeId && sa.EffectiveDate.Date <= group.Key)
                        .OrderByDescending(sa => sa.EffectiveDate)
                        .FirstOrDefaultAsync();

                    //var shift = await _SD_NemoDbContext.Shifts.FirstOrDefaultAsync(s => s.ShiftID == checkIn.ShiftID);
                    if (shiftAllocation.Shift == null) continue;

                    var shiftDuration = shiftAllocation.Shift.EndTime > shiftAllocation.Shift.StartTime
                        ? shiftAllocation.Shift.EndTime - shiftAllocation.Shift.StartTime
                        : (new TimeSpan(24, 0, 0) - shiftAllocation.Shift.StartTime) + shiftAllocation.Shift.EndTime;

                    // Determine if it's a weekend based on shift's weekly off days
                    var currentDayOfWeek = group.Key.DayOfWeek;
                    var currentDayName = currentDayOfWeek.ToString();
                    
                    var weeklyOffDays = shiftAllocation.Shift.ShiftWeeklyoffs?
                        .Select(wo => wo.WeeklyOffDay?.Trim())
                        .Where(wo => !string.IsNullOrEmpty(wo))
                        .ToList() ?? new List<string>();
                    
                    // Check if current day matches any weekly off day
                    // Handle both full names (Saturday, Sunday) and abbreviations (Sat, Sun)
                    var isWeekend = weeklyOffDays.Any(wo => 
                    {
                        var woTrimmed = wo.Trim();
                        // Direct match (case-insensitive)
                        if (string.Equals(woTrimmed, currentDayName, StringComparison.OrdinalIgnoreCase))
                            return true;
                        // Check if it's an abbreviation (e.g., "Sat" matches "Saturday")
                        if (currentDayName.StartsWith(woTrimmed, StringComparison.OrdinalIgnoreCase) ||
                            woTrimmed.StartsWith(currentDayName, StringComparison.OrdinalIgnoreCase))
                            return true;
                        return false;
                    });
                    
                    var overtimeType = isWeekend ? "Weekend" : "Weekday";

                    // For weekends: ALL hours worked are considered overtime
                    // For weekdays: Only hours beyond shift duration are overtime
                    TimeSpan overtime;
                    if (isWeekend)
                    {
                        // Weekend: All worked hours are overtime
                        overtime = workedDuration;
                    }
                    else
                    {
                        // Weekday: Only hours beyond shift duration
                        if (workedDuration <= shiftDuration) continue;
                        overtime = workedDuration - shiftDuration;
                    }

                    var branchOTSetting = await _SD_NemoDbContext.BranchOvertimeSettings
                       .AsNoTracking()
                       .FirstOrDefaultAsync(b => b.CompanyBranchId == branchId);

                    // If branch rule exists and overtime < BranchOTHoursRule, skip this day
                    // Note: For weekends, all hours worked are overtime, so we don't apply the minimum threshold
                    if (!isWeekend && branchOTSetting != null && branchOTSetting.BranchOTHoursRule.HasValue)
                    {
                        var ruleMinutes = branchOTSetting.BranchOTHoursRule.GetValueOrDefault();
                        var overtimeMinutes = overtime.TotalMinutes;

                        if (overtimeMinutes < (double)ruleMinutes)
                            continue;
                    }
                    
                    // For weekends, ensure we have valid overtime (workedDuration > 0)
                    if (isWeekend && overtime.TotalHours <= 0)
                        continue;


                    //if (branchOTSetting != null && overtime.TotalHours < (double)branchOTSetting.BranchOTHoursRule.GetValueOrDefault())
                    //    continue;

                    dailyOtList.Add(new OvertimeDailyDetailModelDto
                    {
                        OvertimeDailyDetailID = Guid.NewGuid(),
                        OverTimeDate = group.Key,
                        CalculatedOT = (decimal)overtime.TotalHours,
                        RevisedCalculatedOT = (decimal)overtime.TotalHours,
                        RequestStatus = "Pending",
                        OverTimeType = overtimeType,
                        ShiftName = shiftAllocation.Shift.ShiftName,
                        CheckInId = checkIn.MovementID,
                        CheckOutId = checkOut.MovementID
                    });
                }

                if (dailyOtList.Any())
                {
                    var totalWeeklyOvertime = dailyOtList
                      .Where(d => d.OverTimeType == "Weekday")
                      .Sum(d => d.CalculatedOT);

                    var totalWeeklyOffOvertime = dailyOtList
                        .Where(d => d.OverTimeType == "Weekend")
                        .Sum(d => d.CalculatedOT);

                    results.Add(new OvertimeMonthlyDetailModelDto
                    {
                        EmployeeID = emp.EmployeeId,
                        EmployeeFirstName = emp.EmployeeFirstName,
                        EmployeeLastName = emp.EmployeeLastName,
                        EmployeeCode = emp.EmployeeCode,
                        AttendanceMonth = startDate.ToString("MMMM"),
                        AttendanceYear = year.ToString(),
                        // TotalOTHoursInMonth = dailyOtList.Sum(d => d.CalculatedOT),
                        TotalOTHoursInMonth = totalWeeklyOvertime,
                        TotalWeekofOTHoursInMonth = totalWeeklyOffOvertime,

                        ProvidedTotalOTHoursInMonth = totalWeeklyOvertime,
                        ProvidedTotalWeekofOTHoursInMonth = totalWeeklyOffOvertime,

                        DailyDetails = dailyOtList
                    });
                }
            }

            return results;
        }





        public async Task BulkInsertOvertimeAsync(OvertimeBulkInsertRequestDto request)
        {
            if (request == null || !request.MonthlyOvertimeDetails.Any())
                return;

            foreach (var monthly in request.MonthlyOvertimeDetails)
            {
                // Map Monthly
                var monthlyEntity = new OverTimeMonthlyDetail
                {
                    OverTimeMonthlyDetailID = monthly.OverTimeMonthlyDetailID,
                    EmployeeID = monthly.EmployeeID,
                    AttendanceMonth = monthly.AttendanceMonth,
                    AttendanceYear = monthly.AttendanceYear,
                    BranchOTSettingID = monthly.BranchOTSettingID,
                    TotalOTHoursInMonth = monthly.TotalOTHoursInMonth,
                    TotalWeekofOTHoursInMonth = monthly.TotalWeekofOTHoursInMonth,
                    ProvidedTotalOTHoursInMonth = monthly.ProvidedTotalOTHoursInMonth,
                    ProvidedTotalWeekofOTHoursInMonth = monthly.ProvidedTotalWeekofOTHoursInMonth
                };

                await _SD_NemoDbContext.OverTimeMonthlyDetails.AddAsync(monthlyEntity);

                // Map Daily
                var dailyEntities = monthly.DailyDetails.Select(d => new OvertimeDailyDetail
                {
                    OvertimeDailyDetailID = d.OvertimeDailyDetailID,
                    CalculatedOT = d.CalculatedOT,
                    RevisedCalculatedOT = d.RevisedCalculatedOT,
                    ApprovelDate = d.ApprovelDate,
                    EmployeeID = d.EmployeeID,
                    BranchOTSettingID = d.BranchOTSettingID,
                    CheckinMovementID = d.CheckinMovementID,
                    CheckOutMovementID = d.CheckOutMovementID,
                    ApprovedByEmployeeID = d.ApprovedByEmployeeID,
                    OverTimeDate = d.OverTimeDate,
                    RequestStatus = d.RequestStatus,
                    OverTimeType = d.OverTimeType
                }).ToList();

                await _SD_NemoDbContext.OvertimeDailyDetails.AddRangeAsync(dailyEntities);
                var empAttendance = await _SD_NemoDbContext.EmployeeAttendances
                    .FirstOrDefaultAsync(x => x.EmployeeId == monthly.EmployeeID
                                  && x.AttendanceMonth == monthly.AttendanceMonth
                                  && x.AttendanceYear == monthly.AttendanceYear);

                if (empAttendance != null)
                {
                    empAttendance.NormalDayOvertime = monthly.ProvidedTotalOTHoursInMonth;
                    empAttendance.WeekOfDayOvetime = monthly.ProvidedTotalWeekofOTHoursInMonth;

                    _SD_NemoDbContext.EmployeeAttendances.Update(empAttendance);
                }
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }




        public async Task<List<OvertimeMonthlyDetailModelDto>> GetOvertimeReportAsync(Guid branchId, string month, string year)
        {
            var monthlyDetails = await _SD_NemoDbContext.OverTimeMonthlyDetails
                .Include(m => m.EmployeeBasicDetail)
                .Where(m => m.EmployeeBasicDetail.CompanyBranchId == branchId &&
                            m.AttendanceMonth == month &&
                            m.AttendanceYear == year)
                .ToListAsync();

            var employeeIds = monthlyDetails.Select(m => m.EmployeeID).ToList();

            var monthNumber = DateTime.ParseExact(month, "MMMM", CultureInfo.InvariantCulture).Month;

            var dailyDetails = await _SD_NemoDbContext.OvertimeDailyDetails
                .Where(d => employeeIds.Contains(d.EmployeeID) &&
                            d.OverTimeDate.HasValue &&
                            d.OverTimeDate.Value.Month == monthNumber &&
                            d.OverTimeDate.Value.Year == int.Parse(year) &&
                            d.RequestStatus == "Approved")
                .ToListAsync();

            var result = monthlyDetails.Select(m => new OvertimeMonthlyDetailModelDto
            {
                OverTimeMonthlyDetailID = m.OverTimeMonthlyDetailID,
                EmployeeID = m.EmployeeID,
                EmployeeFirstName = m.EmployeeBasicDetail.EmployeeFirstName,
                EmployeeLastName = m.EmployeeBasicDetail.EmployeeLastName,
                EmployeeCode = m.EmployeeBasicDetail.EmployeeCode, // Assuming you have FullName
                AttendanceMonth = m.AttendanceMonth,
                AttendanceYear = m.AttendanceYear,
                TotalOTHoursInMonth = m.TotalOTHoursInMonth,
                TotalWeekofOTHoursInMonth = m.TotalWeekofOTHoursInMonth,
                ProvidedTotalOTHoursInMonth = m.ProvidedTotalOTHoursInMonth,
                ProvidedTotalWeekofOTHoursInMonth = m.ProvidedTotalWeekofOTHoursInMonth,

                DailyDetails = dailyDetails
                    .Where(d => d.EmployeeID == m.EmployeeID)
                    .Select(d => new OvertimeDailyDetailModelDto
                    {
                        OvertimeDailyDetailID = d.OvertimeDailyDetailID,
                        OverTimeDate = d.OverTimeDate,
                        CalculatedOT = d.CalculatedOT,
                        RevisedCalculatedOT = d.RevisedCalculatedOT,
                        OverTimeType = d.OverTimeType,
                        RequestStatus = d.RequestStatus
                    }).ToList()
            }).ToList();

            return result;
        }




        public async Task<bool> DeleteOvertimeDataAsync(Guid employeeId, string month, string year)
        {
            // 1. Delete monthly record
            var monthlyRecord = await _SD_NemoDbContext.OverTimeMonthlyDetails
                .FirstOrDefaultAsync(x => x.EmployeeID == employeeId
                                        && x.AttendanceMonth == month
                                        && x.AttendanceYear == year);

            if (monthlyRecord != null)
            {
                _SD_NemoDbContext.OverTimeMonthlyDetails.Remove(monthlyRecord);
            }

            // Convert month string to number (e.g., "September" -> 9)
            int monthInt;
            if (!int.TryParse(month, out monthInt))
            {
                monthInt = DateTime.ParseExact(month, "MMMM", null).Month;
            }
            int yearInt = int.Parse(year);

            // 2. Delete daily records
            var dailyRecords = await _SD_NemoDbContext.OvertimeDailyDetails
                .Where(x => x.EmployeeID == employeeId
                         && x.OverTimeDate.HasValue
                         && x.OverTimeDate.Value.Month == monthInt
                         && x.OverTimeDate.Value.Year == yearInt)
                .ToListAsync();

            if (dailyRecords.Any())
            {
                _SD_NemoDbContext.OvertimeDailyDetails.RemoveRange(dailyRecords);
            }

            return await _SD_NemoDbContext.SaveChangesAsync() > 0;
        }

        //WeeklyOfBranch......................x.................................x.............................x.........................................x..............................................x

        public async Task<BranchWeeklyoff> CreateBranchWeeklyOf(BranchWeeklyoff shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

       

        public List<BranchWeeklyoff> BranchWeeklyOfList()
        {
            var result = _SD_NemoDbContext;
            return result.BranchWeeklyoffs.ToList();
        }

        public async Task<BranchWeeklyoff> BranchWeeklyOfById(Guid BranchWeeklyoffId)
        {

            var shiftMaster = await _SD_NemoDbContext.BranchWeeklyoffs.FindAsync(BranchWeeklyoffId);

            return shiftMaster;

        }


        public async Task<BranchWeeklyoff> BranchWeeklyOfUpdate(BranchWeeklyoff shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteBranchWeeklyOf(Guid BranchWeeklyoffId)
        {
            var shift = await _SD_NemoDbContext.BranchWeeklyoffs.FirstOrDefaultAsync(x => x.BranchWeeklyoffId== BranchWeeklyoffId);
            var result = _SD_NemoDbContext.BranchWeeklyoffs.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
