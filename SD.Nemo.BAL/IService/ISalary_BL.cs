using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ISalary_BL
    {

        Task<List<SalaryEmployeeDetailsFieldDto>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year);


        Task<SalaryResponse> CreateSalary(SalaryDto UserForSalaryDto);

        //List<SalaryFieldResponseDto> SalaryList();
        Task<SalaryFieldResponseDto> SalaryByMonth(string Month);

        Task<List<SalaryFieldResponseDto>> SalaryList(Guid? branchId, string? month, string? year);


        Task<SalaryFieldResponseDto> SalaryById(Guid guidSalaryId);

        Task<SalaryResponse> SalaryUpdate(SalaryUpdateDto UserForSalaryupdateDto);

        Task<bool> DeleteSalary(Guid guidSalaryId);



        Task<List<SalaryFieldResponseDto>> SalaryPaySlipList(Guid employeeId, string month, string salaryYear);

        // List<SalaryFieldResponseDto> SalaryPaySlipList();


        // Task<List<SalaryEmployeeDetailsFieldDto>> SalaryBulkList(Guid BranchID, Guid DepartmetId, Guid DesignationID, string AttendanceMonth);


        Task<List<SalaryEmployeeDetailsFieldDto>> SalaryBulkList(Guid? BranchID, Guid? DepartmetId, Guid? DesignationID, string AttendanceMonth, string AttendanceYear);




        Task<SalaryResponse> CreateBulkSalary(SalaryBulkDto UserForSalaryBulkDto);

        Task<SalaryResponse> SalaryBulkUpdate(SalaryBulkUpdateDto UserForSalaryBulkUpdateDto);



        //SalaryFreezing...............x....................x..........................x......................x.........................x..........................x....................x
        Task<SalaryFreezingResponseDto> CreateSalaryFreezing(SalaryFreezingDto salaryFreezingDto);

        List<SalaryFreezingFieldDto> SalaryFreezingList();

        Task<SalaryFreezingFieldDto> SalaryFreezingById(Guid guidSalaryFreezingId);

        Task<SalaryFreezingResponseDto> SalaryFreezingUpdate(SalaryFreezingDto salaryFreezingDto);

        Task<bool> DeleteSalaryFreezing(Guid guidSalaryFreezingId);
        //Task<List<Salary>> GetPaymentAdviceReportAsync(Guid employeeId, string month, string salaryYear);

        //Task<List<SalaryAdviceDto>> GetPaymentAdviceReport(Guid employeeId, string month, string salaryYear);
        Task<List<SalaryAdviceDto>> GetPaymentAdviceReport(string type, string month, string salaryYear);


        Task<EmployeeCtcAttendanceResponseDto> GetEmployeeCtcAndAttendance(Guid employeeId, string month, string year);

        Task<bool> UpdateEmployeeCtcAndAttendance(EmployeeCtcAttendanceResponseDto dto);

        Task<List<MonthYearDTO>> GetDistinctMonths();

        Task<List<EmployeeIdCodeDto>> GetEmployeesByMonth(string month);

        Task<List<ActiveSalaryRecordDto>> GetActiveSalaryRecords(Guid employeeId, string month, string year);

        Task<SalarySummaryDto> GetSalarySummary(string month, string year);
    }
}
