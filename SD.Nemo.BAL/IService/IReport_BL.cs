using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IReport_BL
    {
        List<DepartmentReportDto> DepartmentReportList();
        List<DesignationReportDto> DesignationReportList();
        List<EmployeeReportDto> EmployeeReportList();
        // List<EmployeeBasicDetailReportDto> TableReportList();

        List<TableNameDto> TableReportList();



        Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync();
        Task<Dictionary<string, List<string>>> GetParticularTableColumns(List<string> tableNames);


        Task<IEnumerable<EmployeeDataReportDto>> EmployeeAllDataReport(List<Guid> employeeIds, List<Guid> departmentIds, List<Guid> designationIds);



        Task<List<SalaryReportFieldDto>> SalaryReportList(Guid branchId, string? month, string? salaryYear, Guid? departmentId, Guid? designationId);
        Task<List<EmployeeWithRolesDto>> GetEmployeesWithRoles();

        //List<SalaryReportFieldDto> SalaryReportList();
        //List<EmployeeContactDetailReportDto> EmployeeContactdetailReport();
        //List<EmployeeEducationDetailReportDto> EmployeeEducationDetailReport();
        Task<List<EmployeeContactDetailReportsDto>> EmployeeContactDetailReportAsync(
              Guid? companyId = null,
              Guid? branchId = null,
              Guid? departmentId = null,
              Guid? designationId = null,
               int? status = null, string? orderBy = null,
    string? groupBy = null);
        Task<List<EmployeeEducationDetailReportsDto>> EmployeeEducationDetailReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null,
            Guid? designationId = null,
            int? status = null , string? orderBy = null,
    string? groupBy = null);

        Task<List<EmployeeNomineeReportsDto>> EmployeeNomineeDetailReportAsync(
      Guid? companyId = null,
      Guid? branchId = null,
      Guid? departmentId = null,
      Guid? designationId = null,
      int? status = null);
        //List<EmployeeNomineeReportDto> EmployeeNomnieDetailReport();
        //List<EmployeeNomineeReportsDto> EmployeenomineeDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);
        //List<EmployeeFamilyContactDetailReportDto> EmployeeFamilyDetailReport();
        //List<EmployeeFamilyContactDetailReportsDto> EmployeeFamilyContactReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);

        Task<List<EmployeeFamilyContactDetailReportsDto>> EmployeeFamilyContactReportAsync(
    Guid? companyId = null,
    Guid? branchId = null,
    Guid? departmentId = null,
    Guid? designationId = null,
    int? status = null);
        Task<List<SalaryReportFieldDto>> EpfReport(string? EstablishmentID, string AttendanceMonth);
        Task<List<Employeeform11DetailsDto>> GetForm11ReportsDetailsAsync(Guid branchId, string month);
        Task<Form3AReportDto> GetForm3AReportsdetailasync(Guid EmployeeId);

        List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(Guid type, DateTime startDate, DateTime endDate);
        List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(string type, DateTime startDate, DateTime endDate);

        //Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync();
        Task<List<EmployeeExtensionReport>> GetEmployeeExtensionReportAsync(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null);



        // Task<List<EmployeeExtensionReport>> GetMenPowerReport();
        Task<object> GetMenPowerReport(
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

        Task<List<SalaryComponentDto>> GetAllEmployeesSalaryComponentsAsync();
        Task AddDaAndCommissionAsync(SalaryComponentPostDto dto);

        Task<GratuityPostDto> AddGratuityAsync(GratuityPostDto gratuityDto);

        Task<List<GratuityGetDto>> GetAllGratuitiesAsync();

        Task<List<GratuityGetDto>> GetGratuitiesByEmployeeIdAsync(Guid employeeId);

        Task<GratuityRuleDto> AddGratuityAsync(GratuityRuleDto gratuityDto);
        Task<GratuityRuleDto> GetAttendenceByIdAsync(Guid id);
        Task UpdateAttendenceAsync(Guid id, GratuityRuleDto gratuityRuleDto);
        List<GratuityRuleDto> GratuityRuleList();

        Task<List<EmployeePersonalDetailFieldDto>> EmployeeBasicDetailAndPersonalListFiltered(
              Guid? branchId, Guid? departmentId, Guid? designationId, int? status, string? orderBy, string? groupBy);

    }
}
