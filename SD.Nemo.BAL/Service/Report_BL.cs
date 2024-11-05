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
    public class Report_BL :IReport_BL
    {

        private readonly IReport_DL _Report_DL;
        private readonly IMapper _mapper;


        public Report_BL(IReport_DL Report_DL, IMapper mapper)
        {
            _Report_DL = Report_DL;
            _mapper = mapper;
        }




        public List<DepartmentReportDto> DepartmentReportList()
        {
            List<Department> Departmentfromdb = _Report_DL.DepartmentReportList();
            List<DepartmentReportDto> departmentReportDtos = _mapper.Map<List<DepartmentReportDto>>(Departmentfromdb);
            return departmentReportDtos;
        }

        public List<DesignationReportDto> DesignationReportList()
        {
            List<Designation> Designationfromdb = _Report_DL.DesignationReportList();
            List<DesignationReportDto> designationReportDtos = _mapper.Map<List<DesignationReportDto>>(Designationfromdb);
            return designationReportDtos;
        }

        public List<EmployeeReportDto> EmployeeReportList()
        {
            List<EmployeeBasicDetail> Designationfromdb = _Report_DL.EmployeeReportList();
            List<EmployeeReportDto> employeeReportDtos = _mapper.Map<List<EmployeeReportDto>>(Designationfromdb);
            return employeeReportDtos;
        }




        //public List<EmployeeBasicDetailReportDto> TableReportList()
        //{
        //    List<EmployeeBasicDetail> EmployeeBasicDetailsfromdb = _Report_DL.TableReportList();
        //    List<EmployeeBasicDetailReportDto> employeeBasicDetailReportDtos = _mapper.Map<List<EmployeeBasicDetailReportDto>>(EmployeeBasicDetailsfromdb);
        //    return employeeBasicDetailReportDtos;
        //}

        //public List<TableNameDto> GetTableNames()
        //{
        //    List<string> tableNamesFromDb = _Report_DL.GetTableNames();
        //    List<TableNameDto> tableNamesDto = tableNamesFromDb.Select(t => new TableNameDto { Payhead = t }).ToList();
        //    return tableNamesDto;
        //}



        public List<TableNameDto> TableReportList()
        {
            List<string> tableNamesFromDb = _Report_DL.TableReportList();
            List<TableNameDto> tableNameDtos = tableNamesFromDb.Select(name => new TableNameDto { TableName = name }).ToList();
            return tableNameDtos;
        }



        public async Task<Dictionary<string, List<string>>> GetAllTableColumnsAsync()
        {
            return await _Report_DL.GetAllTableColumnsAsync();
        }


        public async Task<Dictionary<string, List<string>>> GetParticularTableColumns(List<string> tableNames)
        {
            return await _Report_DL.GetParticularTableColumns(tableNames);
        }



        public async Task<IEnumerable<EmployeeDataReportDto>> EmployeeAllDataReport(List<Guid> employeeIds, List<Guid> departmentIds, List<Guid> designationIds)
        {
            var employeeReports = await _Report_DL.EmployeeAllDataReport(employeeIds, departmentIds, designationIds);
            return _mapper.Map<IEnumerable<EmployeeDataReportDto>>(employeeReports);
        }





        public List<SalaryReportFieldDto> SalaryReportList()
        {
            List<Salary> Salaryfromdb = _Report_DL.SalaryReportList();
            List<SalaryReportFieldDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryReportFieldDto>>(Salaryfromdb);
            return salaryFieldResponseDtos;
        }


        public List<EmployeeContactDetailReportDto> EmployeeContactdetailReport()
        {
            List<EmployeeContactDetail> Emplpoyeefromdb = _Report_DL.EmployeeContactdetailReport();
            List<EmployeeContactDetailReportDto> employeeContactDetailReportDtos = _mapper.Map<List<EmployeeContactDetailReportDto>>(Emplpoyeefromdb);
            return employeeContactDetailReportDtos;
        }

        public List<EmployeeEducationDetailReportDto> EmployeeEducationDetailReport()
        {
            List<EmployeeEducationDetail> Emplpoyeefromdb = _Report_DL.EmployeeEducationDetailReport();
            List<EmployeeEducationDetailReportDto> employeeEducationDetailReportDtos = _mapper.Map<List<EmployeeEducationDetailReportDto>>(Emplpoyeefromdb);
            return employeeEducationDetailReportDtos;
        }



        public List<EmployeeNomineeReportDto> EmployeeNomnieDetailReport()
        {
            List<EmployeeNominee> Emplpoyeefromdb = _Report_DL.EmployeeNomnieDetailReport();
            List<EmployeeNomineeReportDto> employeeNomineeReportDtos = _mapper.Map<List<EmployeeNomineeReportDto>>(Emplpoyeefromdb);
            return employeeNomineeReportDtos;
        }



        public List<EmployeeFamilyContactDetailReportDto> EmployeeFamilyDetailReport()
        {
            List<EmployeeFamilyDetail> Emplpoyeefromdb = _Report_DL.EmployeeFamilyDetailReport();
            List<EmployeeFamilyContactDetailReportDto> employeeFamilyContactDetailReportDtos = _mapper.Map<List<EmployeeFamilyContactDetailReportDto>>(Emplpoyeefromdb);
            return employeeFamilyContactDetailReportDtos;
        }



        public async Task<List<SalaryReportFieldDto>> EpfReport(string? EstablishmentID,  string AttendanceMonth)
        {
            var employeeDetailsFromDb = await _Report_DL.EpfReport(EstablishmentID,  AttendanceMonth);
            var salaryEmployeeDetailsFieldDtos = _mapper.Map<List<SalaryReportFieldDto>>(employeeDetailsFromDb);
            return salaryEmployeeDetailsFieldDtos;
        }

        //int? ContributionRate,
        //ContributionRate,

    }
}
