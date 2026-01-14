using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IShift_DL
    {
        Task<Shift> CreateShift(Shift shift);
        Task<ShiftReportDto> GetShiftReportByBranchAsync(Guid branchId);
        Task<ShiftWeeklyoff> CreateShiftWeeklyOff(ShiftWeeklyoff weeklyOff);

        List<Shift> ShiftList();
        Task<Shift> ShiftById(Guid ShiftID);


        Task<Shift> ShiftUpdate(Shift shift);
        Task DeleteShiftWeeklyOffsByShiftId(Guid shiftId);
        Task<bool> DeleteShift(Guid ShiftID);

        //update code of shift alloation 
        //ShiftAllocation..................x................................x............................x................................x.........................x
        Task<ShiftAllocation> CreateShiftAllocation(ShiftAllocation shift);
        //Task<ShiftEmployeeReportDto> GetShiftEmployeesAsync(Guid shiftId);
        Task<List<ShiftEmployeeReportDto>> GetShiftEmployeesAsync(Guid? shiftId);
        Task<List<ShiftAllocationEmployeeStatusDto>> GetShiftAllocationEmployeesAsync(
            Guid branchId,
            Guid? departmentId,
            Guid? designationId,
            string status);

        Task<(List<ShiftAllocation> Items, int TotalCount)> ShiftAllocationListAsync(
            Guid? branchId,
            Guid? employeeId,
            DateTime? effectiveFrom,
            DateTime? effectiveTo,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
        Task<ShiftAllocation> ShiftAllocationById(Guid ShiftID);


        Task<ShiftAllocation> ShiftAllocationUpdate(ShiftAllocation shift);

        Task<bool> DeleteShiftAllocation(Guid ShiftID);


        //ShiftChange..................x................................x............................x................................x.........................x
        Task<ShiftChangeAndSwap> CreateShiftChange(ShiftChangeAndSwap shift);
        List<ShiftChangeAndSwap> ShiftChangeList(Guid EmployeeID);
        List<ShiftChangeAndSwap> ShiftChangesManagerList(Guid EmployeeID);

        Task<ShiftChangeAndSwap?> ShiftChangeById(Guid EmployeeID);


        Task<ShiftChangeAndSwap> ShiftChangeUpdate(ShiftChangeAndSwap shift);
        Task<ShiftAllocation> GetLastShiftAllocationByEmployeeId(Guid employeeId);
        Task InsertShiftAllocation(ShiftAllocation allocation);
        Task InsertShiftAllocationsWithTransactionAsync(List<ShiftAllocation> allocations);
        Task<bool> DeleteShiftChange(Guid ShiftChangeID);


        //BranchOvertimeSetting........................x.....................................x.........................................x............................................x

        Task<BranchOvertimeSetting> CreateBranchOverTimeSetting(BranchOvertimeSetting shift);
        List<BranchOvertimeSetting> BranchOverTimeSettingList(Guid BranchID);
        Task<BranchOvertimeSetting> BranchOverTimeSettingById(Guid BranchOvertimeSettingID);


        Task<BranchOvertimeSetting> BranchOverTimeSettingUpdate(BranchOvertimeSetting shift);

        Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID);


        //EmployeeAttedneceModuleSetup........................x.....................................x.........................................x............................................x

        Task<EmployeeAttendanceSetup> CreateEmployeeAttendanceSetup(EmployeeAttendanceSetup shift);
        Task BulkInsertAsync(IEnumerable<ShiftAllocation> allocations);

        List<EmployeeAttendanceSetup> EmployeeAttendanceSetupList(Guid EmployeeID);
        Task<EmployeeAttendanceSetup> EmployeeAttendanceSetupById(Guid EmployeeAttendanceSetupID);


        Task<EmployeeAttendanceSetup> EmployeeAttendanceSetupUpdate(EmployeeAttendanceSetup employeeAttendanceSetup);
        Task<bool> DeleteEmployeeAttendanceSetup(Guid EmployeeAttendanceSetupID);

        //OverTimeDailyDetail........................x.....................................x.........................................x............................................x

        Task<OvertimeDailyDetail> CreateOvertimeDailyDetail(OvertimeDailyDetail overtimeDailyDetail);
        List<OvertimeDailyDetail> OvertimeDailyDetailList();
        Task<OvertimeDailyDetail> OvertimeDailyDetailListById(Guid OvertimeDailyDetailID);


        Task<OvertimeDailyDetail> OvertimeDailyDetailUpdate(OvertimeDailyDetail overtimeDailyDetail);
        Task<bool> DeleteOvertimeDailyDetail(Guid OvertimeDailyDetailID);

        Task<List<OvertimeDailyDetail>> GetOvertimeByManagerIdAsync(Guid managerId);
        Task<bool> UpdateOvertimeRequestAsync(OvertimeApprovalUpdateDto dto);
        //OverTimeMonthlyDetail........................x.....................................x.........................................x............................................x

        Task<OverTimeMonthlyDetail> CreateOvertimeMonthlyDetail(OverTimeMonthlyDetail overtimeDailyDetail);
        List<OverTimeMonthlyDetail> OvertimeMonthlyList();
        Task<OverTimeMonthlyDetail> OvertimeMonthlyDetailListById(Guid OverTimeMonthlyDetailID);


        Task<OverTimeMonthlyDetail> OvertimeMonthlyDetailUpdate(OverTimeMonthlyDetail overtimeDailyDetail);
        Task<bool> DeleteOvertimeMonthlyDetail(Guid OverTimeMonthlyDetailID);

        Task<List<OvertimeMonthlyDetailModelDto>> GetMonthlyOvertimeAsync(Guid branchId, int month, int year);

        Task BulkInsertOvertimeAsync(OvertimeBulkInsertRequestDto request);

        Task<List<OvertimeMonthlyDetailModelDto>> GetOvertimeReportAsync(Guid branchId, string month, string year);

        Task<bool> DeleteOvertimeDataAsync(Guid employeeId, string month, string year);

        //WeeklyOfBranch......................x.................................x.............................x.........................................x..............................................x

        Task<BranchWeeklyoff> CreateBranchWeeklyOf(BranchWeeklyoff shift);
        List<BranchWeeklyoff> BranchWeeklyOfList();
        Task<BranchWeeklyoff> BranchWeeklyOfById(Guid BranchWeeklyoffId);


        Task<BranchWeeklyoff> BranchWeeklyOfUpdate(BranchWeeklyoff shift);

        Task<bool> DeleteBranchWeeklyOf(Guid BranchWeeklyoffId);

    }
}
