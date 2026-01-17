using Microsoft.EntityFrameworkCore.Storage;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ISalary_DL
    {
        Task<List<EmployeeBasicDetail>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year);

        Task<Salary> CreateSalary(Salary salary);
        Task<List<SalaryDetail>> CreateSalary(List<SalaryDetail> salaryDetails);
        Task<List<SalaryLoanRecovery>> CreateSalary(List<SalaryLoanRecovery> salaryLoanRecoveries);


        //List<Salary> SalaryList();
        Task<Salary> SalaryByMonth(string Month);

        Task<List<Salary>> SalaryList(Guid? branchId, string? month, string? year);

        Task<Salary> SalaryById(Guid guidSalaryId);
        Task<Salary> SalaryByEmployeeIdandMonth(Guid? guidEmployeeId, string month, string Year);


        Task<Salary> SalaryUpdate(Salary loan);
        Task<EmployeeAttendance> SalaryEmployeeAttendanceUpdate(EmployeeAttendance employeeAttendance);

        Task<List<SalaryDetail>> SalaryUpdate(List<SalaryDetail> salaryDetails);
        Task<List<SalaryLoanRecovery>> SalaryUpdate(List<SalaryLoanRecovery> salaryLoanRecoveries);


        Task<bool> DeleteSalary(Guid guidSalaryId);
        Task<bool> DeleteEmployeeLoanRecoverySalary(Guid EmployeeLoanRecoveryId);


        Task<List<Salary>> SalaryPaySlipList(Guid employeeId, string month, string salaryYear);

        // List<Salary> SalaryPaySlipList();


        // Task<List<EmployeeBasicDetail>> SalaryBulkList(Guid BranchID, Guid DepartmetId, Guid DesignationID, string AttendanceMonth);
        List<ESICalculationMonthLimit> ESICalculationMonthLimitList(Guid? BranchID);
        Task UpdateESIForHighSalaryEmployeesAsync();


        Task<List<EmployeeBasicDetail>> SalaryBulkList(Guid? BranchID, Guid? DepartmetId, Guid? DesignationID, string AttendanceMonth, string AttendanceYear);




        //Task<List<Salary>> CreateBulkSalary(List<Salary> salaries);
        Task<Salary> CreateBulkSalary(Salary salaries);

        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task UpdateLoanColumns(Guid loanPaymentId, Guid loanDueId, decimal newBalance, string remarks);
        Task SaveSalaryBulk(
            List<Salary> salaries,
            List<SalaryDetail> salaryDetails,
            List<EmployeeLoanRecovery> employeeLoanRecoveries,
            List<SalaryLoanRecovery> salaryLoanRecoveries);
        Task<SalaryDetail> CreateSalaryDetail(SalaryDetail salaryDetails);
        Task<SalaryLoanRecovery> CreateBulkSalaryLoanRecovery(SalaryLoanRecovery salaryLoanRecoveries);
        Task<EmployeeLoanRecovery> CreateBulkEmployeeLoanRecovery(EmployeeLoanRecovery employeeLoanRecoveries);

        Task<EmployeeLoanPayment> LoanPaymentAndDueList(Guid? EmployeeId, Guid? EmployeeLoanDueId);
        Task<EmployeeLoanPayment> LoanPaymentAndDueListforDelete(Guid EmployeeLoanDueId, Guid? EmployeeId, string Month, string Year);

        Task<bool> UpdateColumnLoanPayment(Guid id, decimal? newValue);
        Task<bool> UpdateModeLoanDue(Guid id, string? newValue);

        Task<bool> UpdateColumnLoanDue(Guid id, string? newValue);

        Task<bool> UpdateColumnLoanPaymentStatus(Guid id, string? newValue);


        Task<EmployeeTDSHeader> GetActiveTDSHeaderAsync(
      Guid employeeId,
      Guid utilityFinancialYearId);

        Task<EmployeeTDSSchedule> GetTDSScheduleByMonthAsync(
            Guid employeeTDSHeaderId,
            DateTime monthAndYear);

        Task UpdateTDSScheduleAsync(EmployeeTDSSchedule schedule);
        Task UpdateTDSHeaderAsync(EmployeeTDSHeader header);
        Task<Guid> GetPayHeadIdByNameAsync(string payHeadName);



        //SalaryFreezing...................x.......................x.......................x.......................x.........................x
        Task<SalaryFreezing> CreateSalaryFreezing(SalaryFreezing salaryFreezing);
        List<SalaryFreezing> SalaryFreezingList();
        Task<SalaryFreezing> SalaryFreezingById(Guid guidSalaryFreezingId);

        Task<SalaryFreezing> SalaryFreezingUpdate(SalaryFreezing salaryFreezing);

        Task<bool> DeleteSalaryFreezing(Guid guidSalaryFreezingId);

        Task<List<Salary>> PaymentAdviceReport(string type, string month, string salaryYear);

        Task<List<EmployeeLoanPayment>> GetLoanPaymentsAsync(List<Guid?> employeeIds, int month, int year);


        Task<EmployeeBasicDetail> GetEmployeeCtcAndAttendance(Guid employeeId, string month, string year);

        Task<bool> UpdateEmployeeCtcAndAttendance(EmployeeCtcAttendanceUpdate dto);

        Task<List<MonthYearDTO>> GetDistinctMonths();

        Task<List<EmployeeBasicDetail>> GetEmployeesByMonth(string month);

        Task<List<Salary>> GetActiveSalaryRecords(Guid employeeId, string month, string year);

        Task<SalarySummary> GetSalarySummaryByMonth(string month, string year);
        Task<SalarySummary> UpdateOrCreateSalarySummary(string month, string year);
    }
}
