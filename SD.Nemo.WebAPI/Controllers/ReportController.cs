using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReport_BL _Report_BL;
        public ReportController(IReport_BL Report_BL)
        {
            _Report_BL = Report_BL;
        }

        [HttpGet("DepartmentReportList")]
        public List<DepartmentReportDto> DepartmentReportList()
        {
            return _Report_BL.DepartmentReportList();
        }


        [HttpGet("DesignationReportList")]
        public List<DesignationReportDto> DesignationReportList()
        {
            return _Report_BL.DesignationReportList();
        }


        [HttpGet("EmployeeReportList")]
        public List<EmployeeReportDto> EmployeeReportList()
        {
            return _Report_BL.EmployeeReportList();
        }



       


        [HttpGet("TableReportList")]
        public List<TableNameDto> TableReportList()
        {
            return _Report_BL.TableReportList();
        }


       

        [HttpGet]
        [Route("GetAllTableColumns")]
        public async Task<IActionResult> GetAllTableColumns()
        {
            var columns = await _Report_BL.GetAllTableColumnsAsync();
            return Ok(columns);
        }

        [HttpPost]
        [Route("GetParticularTableColumns")]
        public async Task<IActionResult> GetParticularTableColumns([FromBody] List<string> tableNames)
        {
            var columns = await _Report_BL.GetParticularTableColumns(tableNames);
            return Ok(columns);
        }



        [HttpGet("EmployeeAllDataReport")]
        public async Task<ActionResult<IEnumerable<EmployeeDataReportDto>>> EmployeeAllDataReport([FromQuery] List<Guid> employeeIds, [FromQuery] List<Guid> departmentIds, [FromQuery] List<Guid> designationIds)
        {
            var employeeReport = await _Report_BL.EmployeeAllDataReport(employeeIds, departmentIds, designationIds);
            return Ok(employeeReport);
        }



        [HttpGet("SalaryReportList")]
        public List<SalaryReportFieldDto> SalaryReportList()
        {
            return _Report_BL.SalaryReportList();
        }


        [HttpGet("EmployeeContactdetailReport")]
        public List<EmployeeContactDetailReportDto> EmployeeContactdetailReport()
        {
            return _Report_BL.EmployeeContactdetailReport();
        }


        [HttpGet("EmployeeEducationDetailReport")]
        public List<EmployeeEducationDetailReportDto> EmployeeEducationDetailReport()
        {
            return _Report_BL.EmployeeEducationDetailReport();
        }


        [HttpGet("EmployeeNomnieDetailReport")]
        public List<EmployeeNomineeReportDto> EmployeeNomnieDetailReport()
        {
            return _Report_BL.EmployeeNomnieDetailReport();
        }


        [HttpGet("EmployeeFamilyDetailReport")]
        public List<EmployeeFamilyContactDetailReportDto> EmployeeFamilyDetailReport()
        {
            return _Report_BL.EmployeeFamilyDetailReport();
        }


        [HttpGet("EpfReport")]
        public async Task<List<SalaryReportFieldDto>> EpfReport(string? EstablishmentID, string AttendanceMonth)
        {
            return await _Report_BL.EpfReport(EstablishmentID,  AttendanceMonth);
        }




        //int? ContributionRate
        //ContributionRate
    }
}
