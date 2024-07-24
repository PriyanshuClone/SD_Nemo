using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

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



    }
}
