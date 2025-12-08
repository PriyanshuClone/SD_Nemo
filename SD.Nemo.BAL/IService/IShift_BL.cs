using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IShift_BL
    {
        Task<ShiftResponseDto> CreateShift(ShiftDto UserForShiftDto);
        Task<ShiftReportDto> GetShiftReportByBranchAsync(Guid branchId);

        List<ShiftDto> ShiftList();

        Task<ShiftDto> ShiftById(Guid ShiftID);


        Task<ShiftResponseDto> ShiftUpdate(ShiftDto UserForShiftDto);

        Task<bool> DeleteShift(Guid ShiftID);

        //ShiftAllocation
        Task<ShiftResponseDto> CreateShiftAllocation(ShiftAllocationDto UserForShiftDto);
        Task<List<ShiftEmployeeReportDto>> GetShiftEmployeesAsync(Guid? shiftId);
        Task<List<ShiftAllocationEmployeeStatusDto>> GetShiftAllocationEmployeesAsync(
            Guid branchId,
            Guid? departmentId,
            Guid? designationId,
            string status);

        Task<PagedResult<ShiftAllocationResponseDto>> ShiftAllocationListAsync(
            Guid? branchId,
            Guid? employeeId,
            DateTime? effectiveFrom,
            DateTime? effectiveTo,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<ShiftAllocationResponseDto> ShiftAllocationById(Guid ShiftAllocationID);


        Task<ShiftResponseDto> ShiftAllocationUpdate(ShiftAllocationDto UserForShiftDto);

        Task<bool> DeleteShiftAllocation(Guid ShiftAllocationID);



        //ShiftChange
        Task<ShiftResponseDto> CreateShiftChange(ShiftChangeAndSwapDto UserForShiftDto);

        List<ShiftChangeAndSwapResponseDto> ShiftChangeList(Guid EmployeeID);
        List<ShiftChangeAndSwapResponseDto> ShiftChangesManagerList(Guid EmployeeID);


        Task<ShiftChangeAndSwapResponseDto> ShiftChangeById(Guid shiftID);


        Task<ShiftResponseDto> ShiftChangeUpdate(ShiftChangeAndSwapDto UserForShiftDto);
        Task<ShiftAllocationResponseDto> GetLastShiftAllocationWithDetails(Guid employeeId);
        Task<bool> DeleteShiftChange(Guid ShiftChangeID);

        //BranchOverTime ...................x.................................x..............................x.................................x................................x

        Task<ShiftResponseDto> CreateBranchOverTimeSetting(BranchOvertimeSettingDto UserForShiftDto);

        List<BranchOvertimeSettingDto> BranchOverTimeSettingList(Guid BranchID);

        Task<BranchOvertimeSettingDto> BranchOverTimeSettingById(Guid BranchOvertimeSettingID);


        Task<ShiftResponseDto> BranchOverTimeSettingUpdate(BranchOvertimeSettingDto UserForShiftDto);

        Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID);


        //EmployeeAttendenceSetup ...................x.................................x..............................x.................................x................................x

        Task<ShiftResponseDto> CreateEmployeeAttendanceSetup(EmployeeAttendanceSetupDto UserForShiftDto);
        Task BulkInsertAsync(IEnumerable<ShiftAllocationDto> allocationDtos);


        List<EmployeeAttendanceSetupDto> EmployeeAttendanceSetupList(Guid EmployeeID);

        Task<EmployeeAttendanceSetupDto> EmployeeAttendanceSetupById(Guid EmployeeAttendanceSetupID);


        Task<ShiftResponseDto> EmployeeAttendanceSetupUpdate(EmployeeAttendanceSetupDto UserForShiftDto);

        Task<bool> DeleteEmployeeAttendanceSetup(Guid EmployeeAttendanceSetupID);

        //OverTimeDaily ...................x.................................x..............................x.................................x................................x

        Task<ShiftResponseDto> CreateOvertimeDailyDetail(OvertimeDailyDetailDto UserForOvertimeDailyDetailDto);

        List<OvertimeDailyDetailDto> OvertimeDailyDetailList();

        Task<OvertimeDailyDetailDto> OvertimeDailyDetailListById(Guid OvertimeDailyDetailID);


        Task<ShiftResponseDto> OvertimeDailyDetailUpdate(OvertimeDailyDetailDto UserForOvertimeDailyDetailDto);

        Task<bool> DeleteOvertimeDailyDetail(Guid OvertimeDailyDetailID);
        Task<List<OvertimeDailyDetail>> GetManagerOvertimeAsync(Guid managerId);

        Task<bool> UpdateOvertimeRequestAsync(OvertimeApprovalUpdateDto dto);

        //OverTimeMonthly ...................x.................................x..............................x.................................x................................x

        Task<ShiftResponseDto> CreateOvertimeMonthlyDetail(OverTimeMonthlyDetailDto UserForOvertimeDailyDetailDto);

        List<OverTimeMonthlyDetailDto> OvertimeMonthlyList();

        Task<OverTimeMonthlyDetailDto> OvertimeMonthlyDetailListById(Guid OverTimeMonthlyDetailID);


        Task<ShiftResponseDto> OvertimeMonthlyDetailUpdate(OverTimeMonthlyDetailDto UserForOvertimeDailyDetailDto);

        Task<bool> DeleteOvertimeMonthlyDetail(Guid OverTimeMonthlyDetailID);
        Task<List<OvertimeMonthlyDetailModelDto>> GetMonthlyOvertimeAsync(Guid branchId, int month, int year);

        Task BulkInsertOvertimeAsync(OvertimeBulkInsertRequestDto request);

        Task<List<OvertimeMonthlyDetailModelDto>> GetOvertimeReportAsync(Guid branchId, string month, string year);

        Task<bool> DeleteOvertimeDataAsync(Guid employeeId, string month, string year);

        //BranchWeeklyOF......................................................x...............................x.....................................x........................................x...............x
        Task<ShiftResponseDto> CreateBranchWeeklyOf(BranchWeeklyoffDto UserForShiftDto);

        List<BranchWeeklyoffDto> BranchWeeklyOfList();

        Task<BranchWeeklyoffDto> BranchWeeklyOfById(Guid BranchWeeklyoffId);


        Task<ShiftResponseDto> BranchWeeklyOfUpdate(BranchWeeklyoffDto UserForShiftDto);

        Task<bool> DeleteBranchWeeklyOf(Guid BranchWeeklyoffId);

    }
}
