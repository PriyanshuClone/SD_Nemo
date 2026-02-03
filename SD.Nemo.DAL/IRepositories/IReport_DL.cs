using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IReport_DL
    {
        List<Department> DepartmentReportList();
        List<Designation> DesignationReportList();
        List<EmployeeBasicDetail> EmployeeReportList();
        List<string> TableReportList();

        Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync();

        Task<Dictionary<string, List<string>>> GetParticularTableColumns(List<string> tableNames);

        Task<IEnumerable<EmployeeReport>> EmployeeAllDataReport(List<Guid> employeeIds, List<Guid> departmentIds, List<Guid> designationIds);

        IQueryable<Salary> SalaryReportList(Guid branchId, string? month, string? salaryYear, Guid? departmentId, Guid? designationId);
        Task<List<SalaryDetail>> GetSalaryDetailsInBulk(List<Guid> salaryIds);
        Task<List<SalaryLoanRecovery>> GetSalaryLoanRecoveriesInBulk(List<Guid> salaryIds);
        Task<List<EmployeeleaveDetail>> GetEmployeeLeaveDetailsInBulk(List<Guid> employeeIds);
        Task<List<EmployeeStatutoryIdentityNo>> GetEmployeeStatutoryDetailsInBulk(List<Guid> employeeIds);
        Task<List<EmployeeFamilyDetail>> GetEmployeeFamilyDetailsInBulk(List<Guid> employeeIds);
        Task<List<EmployeeWithRolesDto>> GetEmployeesWithRoles();
        Task<List<EmployeeBankDetail>> GetEmployeeBankDetailsInBulk(List<Guid> employeeIds);
        Task<List<AddressDetail>> GetEmployeeAddressDetailsInBulk(List<Guid> employeeIds);
        Task<List<EmployeeContactDetail>> GetEmployeeContactDetailsInBulk(List<Guid> employeeIds);
        Task<List<EmployeeIdentificationProof>> GetEmployeeIdentificationProofsInBulk(List<Guid> employeeIds);







        //List<EmployeeContactDetail> EmployeeContactdetailReport(Guid ? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);
        public IQueryable<EmployeeEducationDetail> EmployeeEducationDetailReport(
              Guid? companyId = null,
              Guid? branchId = null,
              Guid? departmentId = null,
              Guid? designationId = null,
              int? status = null);
        public IQueryable<EmployeeContactDetail> EmployeeContactdetailReport(
                   Guid? companyId = null,
                   Guid? branchId = null,
                   Guid? departmentId = null,
                   Guid? designationId = null,
                   int? status = null, string? orderBy = null,
    string? groupBy = null);
        public IQueryable<EmployeeNominee> EmployeeNomineeDetailReport(
                   Guid? companyId = null,
                   Guid? branchId = null,
                   Guid? departmentId = null,
                   Guid? designationId = null,
                   int? status = null);
        //List<EmployeeEducationDetail> EmployeeEducationDetailReport( Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);
        //List<EmployeeEducationDetail> EmployeeEducationDetailReport();
        //List<EmployeeContactDetail> EmployeeContactdetailReport();
        // List<Salary> SalaryReportList();
        //List<EmployeeNominee> EmployeeNomnieDetailReport();
        //Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync();
        //List<EmployeeNominee> EmployeeNomnieDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);
        //List<EmployeeFamilyDetail> EmployeeFamilyDetailReport();
        //List<EmployeeFamilyDetail> EmployeeFamilyDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);

        public IQueryable<EmployeeFamilyDetail> EmployeeFamilyDetailReport(
             Guid? companyId = null,
             Guid? branchId = null,
             Guid? departmentId = null,
             Guid? designationId = null,
             int? status = null);


        Task<List<Salary>> EpfReport(string? EstablishmentID, string AttendanceMonth);

        Task<List<EmployeeBasicDetail>> GetForm11ReportsDetailsAsync(Guid branchId, string month);
        Task<EmployeeBasicDetail> GetForm3AReportsdetailasync(Guid EmployeeId);

        List<ReimbursementRequest> ReimbursementRequestListByType(Guid type, DateTime startDate, DateTime endDate);

        List<ReimbursementRequest> ReimbursementRequestListByType(string type, DateTime startDate, DateTime endDate);

        Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);



        //Task<List<EmployeeExtensionReport>> GetMenPowerReportAsync();
        Task<List<EmployeeExtensionReport>> GetMenPowerReportAsync(
      string? branchName = null,
      string? departmentName = null,
      string? designationName = null,
      int? month = null,
      int? year = null,
      string? status = null);

        Task<List<PFAndESIReport>> GetEmployeePFReport();
        Task<List<PFAndESIReport>> GetESIReport();

        /// <summary>
        /// Gets distinct month and year combinations from Employee PF Report data
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        Task<List<MonthYearDTO>> GetEmployeePFReportDistinctMonthYear();

        /// <summary>
        /// Gets distinct month and year combinations from ESI Report data
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        Task<List<MonthYearDTO>> GetESIReportDistinctMonthYear();

        Task<List<SalarySummaryDTO>> GetSalarySummaries();

        Task<List<SalarybranchDto>> GetSalaryDetail(Guid? companyBranchId = null);

        Task<List<EmployeeLoanReportDto>> GetEmployeeLoanReportAsync(Guid? branchId = null, int? month = null, int? year = null);
        Task<IncrementLetterDto> GetIncrementLetterAsync(Guid employeeId, string financialYear);

        Task<List<IncrementLetterDto>> GetAllIncrementLettersAsync();
        Task<List<SalaryComponentDto>> GetSalaryComponentByEmployeeIdAsync(Guid employeeId);
        Task AddDaAndCommissionAsync(SalaryComponentPostDto dto);
        Task<List<SalaryComponentDto>> GetAllEmployeesSalaryComponentsAsync();

        Task<Gratuity> AddGratuityAsync(Gratuity gratuity);

        Task<GratuityRule> AddGratuityRules(GratuityRule gratuity);


        Task UpdateAttendenceAsync(GratuityRule rule);

        Task<GratuityRule> GetGratuityRuleByIdAsync(Guid id);
        List<GratuityRule> GetAllGraruitiesRules();

        Task<List<GratuityGetDto>> GetAllGratuitiesAsync();
        Task<List<GratuityGetDto>> GetGratuitiesByEmployeeIdAsync(Guid employeeId);

        Task<List<EmployeePersonalDetail>> EmployeeBasicDetailAndPersonalListFiltered(
                        Guid? branchId, Guid? departmentId, Guid? designationId, int? status, string? orderBy, string? groupBy);

    }
}
