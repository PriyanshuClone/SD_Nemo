using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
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
        [ProducesResponseType(typeof(List<SalaryReportFieldDto>), 200)]
        public async Task<IActionResult> SalaryReportList([FromQuery] Guid branchId, [FromQuery] string? month = null, [FromQuery] string? salaryYear = null, [FromQuery] Guid? departmentId = null, [FromQuery] Guid? designationId = null)
        {
            try
            {
                var result = await _Report_BL.SalaryReportList(branchId, month, salaryYear, departmentId, designationId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetEmployeesWithRoles")]
        [ProducesResponseType(typeof(List<EmployeeWithRolesDto>), 200)]
        public async Task<IActionResult> GetEmployeesWithRoles()
        {
            try
            {
                var result = await _Report_BL.GetEmployeesWithRoles();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
  


        [HttpGet("GetEmployeeContactDetailsReport")]
        public async  Task<IActionResult> GetEmployeeContactDetails( Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null , string? orderBy = null,
    string? groupBy = null)
       {
            try
            {
                var result = await _Report_BL.EmployeeContactDetailReportAsync(companyId, branchId, departmentId, designationId, status, orderBy, groupBy);

                if (result == null || !result.Any())
                    return NotFound("No employee contact details found for the given filters.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        [HttpGet("EmployeeEducationDetailReport")]
        public async Task<IActionResult> EmployeeEducationDetailReport( Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null, string? orderBy = null, string? groupBy = null)

        {
            try
            {
                var result = await _Report_BL.EmployeeEducationDetailReportAsync( companyId, branchId, departmentId, designationId, status, orderBy, groupBy);

                if (result == null || !result.Any())
                    return NotFound("No employee education details found for the given filters.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("EmployeenomineeDetailReport")]
        public  async Task<IActionResult> EmployeenomineeDetailReport(Guid? companyId = null, Guid? branchId = null, Guid? departmentId = null, Guid? designationId = null, int? status = null)
        {
            try
            {
                var result = await _Report_BL.EmployeeNomineeDetailReportAsync(companyId, branchId, departmentId, designationId, status);

                if (result == null || !result.Any())
                    return NotFound("No employee nominee details found for the given filters.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }


        [HttpGet("EmployeeFamilyDetailReport")]
        public async Task<IActionResult> EmployeeFamilyDetailReport(
            Guid? companyId = null,
            Guid? branchId = null,
            Guid? departmentId = null,
            Guid? designationId = null,
            int? status = null)
        {
            try
            {
                var result = await _Report_BL.EmployeeFamilyContactReportAsync(
                    companyId, branchId, departmentId, designationId, status);

                if (result == null || !result.Any())
                    return NotFound("No employee family details found for the given filters.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        //

        //[AllowAnonymous]
        //[HttpGet("EmployeeEducationDetailReport")]
        //public List<EmployeeEducationDetailReportDto> EmployeeEducationDetailReport()
        //{
        //    return _Report_BL.EmployeeEducationDetailReport();
        //}

        //    [AllowAnonymous]
        //[HttpGet("EmployeeNomnieDetailReport")]
        //public List<EmployeeNomineeReportDto> EmployeeNomnieDetailReport()
        //{
        //    return _Report_BL.EmployeeNomnieDetailReport();
        //}

        //[AllowAnonymous]
        //[HttpGet("EmployeeFamilyDetailReport")]
        //public List<EmployeeFamilyContactDetailReportDto> EmployeeFamilyDetailReport()
        //{
        //    return _Report_BL.EmployeeFamilyDetailReport();
        //}


        [HttpGet("EpfReport")]
        public async Task<List<SalaryReportFieldDto>> EpfReport(string? EstablishmentID, string AttendanceMonth)
        {
            return await _Report_BL.EpfReport(EstablishmentID, AttendanceMonth);
        }


        [HttpGet("GetForm11ReportDetails")]
        public async Task<IActionResult> GetForm11ReportDetails(Guid branchId, string month)
        {
            try
            {
                var employeeDetails = await _Report_BL.GetForm11ReportsDetailsAsync(branchId, month);
                return Ok(employeeDetails);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("GetForm3AReportsdetailasync")]
        public async Task<IActionResult> GetForm3AReportsdetailasync(Guid EmployeeId)
        {
            var actionName = ControllerContext.ActionDescriptor.ActionName;
            var httpMethod = HttpContext.Request.Method;
            var fullUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}/api/{ControllerContext.ActionDescriptor.ControllerName}/{actionName}";
            try
            {
                var employeeDetails = await _Report_BL.GetForm3AReportsdetailasync(EmployeeId);
                return Ok(employeeDetails);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("ReimbursementRequestList")]
        public List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(Guid type, DateTime startDate, DateTime endDate)
        {
            return _Report_BL.ReimbursementRequestListByType(type, startDate, endDate);
        }

        [HttpGet("ReimbursementRequestLists")]
        public List<ReimbursementRequestFieldDto> ReimbursementRequestListByType(string type, DateTime startDate, DateTime endDate)
        {
            return _Report_BL.ReimbursementRequestListByType(type, startDate, endDate);
        }



        //[AllowAnonymous]
        //[HttpGet("GetEmployeeExtensionReport")]
        //public async Task<IActionResult> GetEmployeeExtensionReport()
        //{
        //    var data = await _Report_BL.GetEmployeeExtensionReportAsync();
        //    return Ok(data);
        //}

        [HttpGet("GetEmployeeExtensionReport")]
        public async Task<IActionResult> GetEmployeeExtensionReport(
     Guid? companyId = null,
     Guid? branchId = null,
     Guid? departmentId = null,
     Guid? designationId = null,
     int? status = null)
        {
            try
            {
                var result = await _Report_BL.GetEmployeeExtensionReportAsync(
                    companyId, branchId, departmentId, designationId, status);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }




        [HttpGet("GetMenPowerReport")]
        [ProducesResponseType(typeof(SimpleResponseDto), 200)]
        public async Task<IActionResult> GetMenPowerReport(
    [FromQuery] string? branchName,
    [FromQuery] string? departmentName,
    [FromQuery] string? designationName,
    [FromQuery] int? month,
    [FromQuery] int? year,
    [FromQuery] string? status)
        {
            var result = await _Report_BL.GetMenPowerReport(branchName, departmentName, designationName, month, year, status);

            return Ok(result);
        }




        [HttpGet("GetEmployeePFReport")]
        public async Task<IActionResult> GetEmployeePFReport()
        {
            var data = await _Report_BL.GetEmployeePFReport();
            return Ok(data);
        }

        [HttpGet("GetESIReport")]
        public async Task<IActionResult> GetESIReport()
        {
            var data = await _Report_BL.GetESIReport();
            return Ok(data);
        }

        /// <summary>
        /// API Endpoint: Gets distinct month and year combinations from Employee PF Report data
        /// This endpoint returns all unique month and year combinations available in the PF report
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        [HttpGet("GetEmployeePFReportDistinctMonthYear")]
        public async Task<IActionResult> GetEmployeePFReportDistinctMonthYear()
        {
            try
            {
                var data = await _Report_BL.GetEmployeePFReportDistinctMonthYear();
                
                if (data == null || !data.Any())
                    return NotFound("No month and year data found in PF report.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// API Endpoint: Gets distinct month and year combinations from ESI Report data
        /// This endpoint returns all unique month and year combinations available in the ESI report
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        [HttpGet("GetESIReportDistinctMonthYear")]
        public async Task<IActionResult> GetESIReportDistinctMonthYear()
        {
            try
            {
                var data = await _Report_BL.GetESIReportDistinctMonthYear();
                
                if (data == null || !data.Any())
                    return NotFound("No month and year data found in ESI report.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetSalarySummaries")]
        public async Task<IActionResult> GetSalarySummaries()
        {
            var summaries = await _Report_BL.GetSalarySummaries();
            return Ok(summaries);
        }


        [HttpGet("GetSalaryDetail")]
        public async Task<IActionResult> GetSalaryDetail(Guid? companyBranchId = null)
        {
            var summaries = await _Report_BL.GetSalaryDetail(companyBranchId);
            return Ok(summaries);
        }

        [HttpGet("GetEmployeeLoanReport")]
        public async Task<IActionResult> GetEmployeeLoanReport(Guid? branchId = null, int? month = null, int? year = null)
        {
            var result = await _Report_BL.GetEmployeeLoanReportAsync(branchId, month, year);
            return Ok(result);
        }



        [HttpGet("GetIncrementLetter")]
        public async Task<IActionResult> GetIncrementLetter(Guid employeeId, string financialYear)
        {
            var result = await _Report_BL.GetIncrementLetterAsync(employeeId, financialYear);
            if (result == null)
                return NotFound("Increment letter data not found");

            return Ok(result);
        }

        [HttpGet("GetAllIncrementLetters")]
        public async Task<IActionResult> GetAllIncrementLettersAsync()
        {
            var result = await _Report_BL.GetAllIncrementLettersAsync();
            if (result == null)
                return NotFound("Increment letter data not found");

            return Ok(result);
        }


        [HttpGet("GetSalaryComponentByEmployeeId")]
        public async Task<IActionResult> GetSalaryComponentByEmployeeId(Guid employeeid)
        {
            var result = await _Report_BL.GetSalaryComponentByEmployeeIdAsync(employeeid);
            if (result == null)
                return NotFound("salary   data not found");

            return Ok(result);
        }


        [HttpGet("GetAllEmployeesSalaryComponents")]
        public async Task<IActionResult> GetAllEmployeesSalaryComponents()
        {
            var result = await _Report_BL.GetAllEmployeesSalaryComponentsAsync();
            if (result == null)
                return NotFound("salary   data not found");

            return Ok(result);
        }




        [HttpPost("AddDaAndCommissionAsync")]
        public async Task<IActionResult> AddDaAndCommissionAsync([FromBody] SalaryComponentPostDto dto)
        {
            try
            {
                await _Report_BL.AddDaAndCommissionAsync(dto);
                return Ok("Salary components saved successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPost("AddGratuityRules")]
        public async Task<IActionResult> AddGratuityRule([FromBody] GratuityRuleDto gratuityDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _Report_BL.AddGratuityAsync(gratuityDto);
            return Ok(result);
        }


        [HttpGet("GetGratuityRuleById")]
        public async Task<IActionResult> GetGratuityRuleById(Guid id)
        {
            var result = await _Report_BL.GetAttendenceByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Gratuity Rule not found" });

            return Ok(result);
        }


        //[AllowAnonymous]
        //[HttpPut("UpdateGratuityRule")]
        //public async Task<IActionResult> UpdateGratuityRule(Guid id, [FromBody] GratuityRuleDto gratuityRuleDto)
        //{
        //    if (gratuityRuleDto == null)
        //        return BadRequest(new { message = "Invalid data" });

        //    var existing = await _Report_BL.GetAttendenceByIdAsync(id);
        //    if (existing == null)
        //        return NotFound(new { message = "Gratuity Rule not found" });

        //    await _Report_BL.UpdateAttendenceAsync(id, gratuityRuleDto);

        //    return NoContent(); 
        //}



        [HttpPut("UpdateGratuityRule")]
        public async Task<IActionResult> UpdateGratuityRule(Guid id, [FromBody] GratuityRuleDto gratuityRuleDto)
        {
            if (gratuityRuleDto == null)
                return BadRequest(new { message = "Invalid data" });

            var existing = await _Report_BL.GetAttendenceByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = "Gratuity Rule not found" });

            await _Report_BL.UpdateAttendenceAsync(id, gratuityRuleDto);

            var updatedRecord = await _Report_BL.GetAttendenceByIdAsync(id);

            return Ok(updatedRecord);
        }



        [HttpGet("GratuityRuleList")]
        public List<GratuityRuleDto> GratuityRuleList()
        {
            return _Report_BL.GratuityRuleList();
        }



        [HttpPost("AddGratuity")]
        public async Task<IActionResult> AddGratuity([FromBody] GratuityPostDto gratuityDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _Report_BL.AddGratuityAsync(gratuityDto);
            return Ok(result);
        }



        [HttpGet("GetAllGratuities")]
        public async Task<IActionResult> GetAllGratuitiesAsync()
        {
            var result = await _Report_BL.GetAllGratuitiesAsync();
            if (result == null)
                return NotFound("salary   data not found");

            return Ok(result);
        }



        [HttpGet("GetGratuitiesByEmployeeId")]
        public async Task<IActionResult> GetGratuitiesByEmployeeIdAsync(Guid employeeid)
        {
            var result = await _Report_BL.GetGratuitiesByEmployeeIdAsync(employeeid);
            if (result == null)
                return NotFound("salary   data not found");

            return Ok(result);
        }

        [HttpGet("EmployeeBasicDetailReportbyFiltered")]
        public async Task<ActionResult<List<EmployeePersonalDetailFieldDto>>> EmployeeBasicDetailReportbyFiltered(
            [FromQuery] Guid? branchId = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] Guid? designationId = null,
            [FromQuery] int? status = null,
            [FromQuery] string? orderBy = null,
            [FromQuery] string? groupBy = null)  
        {
            var result = await _Report_BL.EmployeeBasicDetailAndPersonalListFiltered(branchId, departmentId, designationId, status, orderBy, groupBy);

            if (result == null || result.Count == 0)
                return NotFound("No active employees found with the given filters.");

            return Ok(result);
        }



    }
}
