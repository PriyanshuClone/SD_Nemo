using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;
using Serilog;
using System.Text.Json;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollController : ControllerBase
    {
        private readonly IPayRoll_BL _PayRoll_BL;
        private readonly ILogger<PayRollController> _logger;
        public PayRollController(IPayRoll_BL payroll_BL, ILogger<PayRollController> logger)
        {
            _PayRoll_BL = payroll_BL;
            _logger = logger;
        }

        [HttpPost("CreatePayHead")]
        public async Task<IActionResult> CreatePayHead([FromBody] PayHeadDto obj_PayHeadDto)
        {
            _logger.LogInformation("Entering CreatePayHead in Controller with Request:{PayHeadDto}", obj_PayHeadDto);
            if (obj_PayHeadDto == null || !ModelState.IsValid)
                return BadRequest();
            _logger.LogInformation("Entering  _PayRoll_BL.CreatePayHead :{PayHeadDto}", obj_PayHeadDto);
            var result = await _PayRoll_BL.CreatePayHead(obj_PayHeadDto);

            if (!result.IsSuccessfulPayHead)
            {
                _logger.LogInformation("CreatePayHead failed. Errors: {@Errors}", result.Errors);
                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            _logger.LogInformation(" CreatePayHead in Controller with Response:{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }






        [HttpGet("PayHeadList")]
        public List<PayHeadDto> PayHeadList()
        {
            _logger.LogInformation("Payheadlist in controller start here..");
            var result = _PayRoll_BL.PayHeadList();
            _logger.LogInformation("PayHeadList in controller with List{result}", result);
            return result;
        }

        [HttpGet("PayHeadById")]

        public async Task<ActionResult<PayHeadDto>> PayHeadById(Guid guidPayHeadId)
        {
            _logger.LogInformation("PayHeadById in controller with Request{guidPayHeadId}", guidPayHeadId);
            var payheadDto = await _PayRoll_BL.PayHeadById(guidPayHeadId);
            if (payheadDto == null)
            {
                return NotFound("invalid Id");
            }

            _logger.LogInformation("PayHeadById in controller with Response{payheadDto}", payheadDto);

            return Ok(payheadDto);
        }


        [HttpPut("PayHeadUpdate")]
        public async Task<ActionResult> PayHeadUpdate([FromBody] PayHeadDto payHeadDto)
        {
            _logger.LogInformation("PayHeadUpdate in controller start here with Request{PayHeadDto}", payHeadDto);
            if (payHeadDto.PayHeadId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadUpdate(payHeadDto);

            _logger.LogInformation("successfully update PayHead...  ");

            return NoContent();
        }


        [HttpDelete("DeletePayHead")]
        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            _logger.LogInformation("DeletePayHead in controller with Request{guidPayHeadId}", guidPayHeadId);
            var PayHeadToDelet = await _PayRoll_BL.DeletePayHead(guidPayHeadId);

            _logger.LogInformation("DeletePayHead in controller with Response{PayHeadToDelet}", PayHeadToDelet);

            return PayHeadToDelet;

        }



        ///payheaddetail...............................x...........................................x.........................................x............................................x.......................................x




        [HttpPost("CreatePayHeadDetail")]
        public async Task<IActionResult> CreatePayHeadDetail([FromBody] PayHeadDetailDto obj_PayHeadDetailDto)
        {
            _logger.LogInformation("CreatePayHeadDetail in Controller with request{PayHeadDetailDto}", obj_PayHeadDetailDto);
            if (obj_PayHeadDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadDetail(obj_PayHeadDetailDto);


            if (!result.IsSuccessfulPayHeadDetail)
            {

                _logger.LogError("failed to create data {result.Errors}", result.Errors);
                return BadRequest(new PayHeadDetailResponse { Errors = result.Errors });
            }

            _logger.LogInformation("CreatePayHeadDetail in Controller with Response{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }

        [HttpGet("PayHeadDetailList")]
        public List<PayHeadFieldResponseList> PayHeadDetailList()
        {
            _logger.LogInformation("PayHeadDetailList in controller start here..");
            var result = _PayRoll_BL.PayHeadDetailList();

            _logger.LogInformation("PayHeadDetailList in controller end here. with Response{result}.", result);

            return result;
        }

        [HttpGet("PayHeadDetailById")]

        public async Task<ActionResult<PayHeadDetailDto>> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("PayHeadDetailById in controller start here with Request{guidPayHeadDetailId}..", guidPayHeadDetailId);

            var payheadDetailDto = await _PayRoll_BL.PayHeadDetailById(guidPayHeadDetailId);
            if (payheadDetailDto == null)
            {
                _logger.LogError("failed to fetch data by id {guidPayHeadDetailId}", guidPayHeadDetailId);
                return NotFound("invalid Id");
            }

            _logger.LogInformation("PayHeadDetailList in controller end here. with Response{payheadDetailDto}.", payheadDetailDto);

            return (payheadDetailDto);
        }


        [HttpPut("PayHeadDetailUpdate")]
        public async Task<ActionResult> PayHeadDetailUpdate([FromBody] PayHeadDetailDto payHeadDetailDto)
        {
            _logger.LogInformation("PayHeadDetailUpdate in controller with Request{PayHeadDetailDto}", payHeadDetailDto);
            if (payHeadDetailDto.PayHeadDetailId == null || !ModelState.IsValid)
            {
                _logger.LogError("failed to update data with bad request");
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadDetailUpdate(payHeadDetailDto);

            _logger.LogInformation("Succesfully PayHeadDetailUpdate in controller ..");
            return NoContent();
        }


        [HttpDelete("DeletePayHeadDetail")]
        public async Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("DeletePayHeadDetail in controller start here with Request{guidPayHeadDetailId}", guidPayHeadDetailId);
            var DeletePayHeadDetailToDelet = await _PayRoll_BL.DeletePayHeadDetail(guidPayHeadDetailId);

            _logger.LogInformation("DeletePayHeadDetail in controller end here with Response{DeletePayHeadDetailToDelet}", DeletePayHeadDetailToDelet);

            return DeletePayHeadDetailToDelet;

        }
        ////payheadCalculation.................x..................................x..................................x................................x...................x


        [HttpGet("PayHeadCommanList")]
        public async Task<List<PayHeadFieldResponseList>> PayHeadCommanList(Guid? companyBranchId = null)
        {
            _logger.LogInformation("PayHeadCommanList in controller start here..");
            var result = await _PayRoll_BL.PayHeadCommanList(companyBranchId);
            _logger.LogInformation("PayHeadCommanList in controller end here..with response: {result}", JsonSerializer.Serialize(result));
            return result;
        }



        /// PayHeadTemplate........................x..............x............x............x....

        [HttpGet("GetPayHeadTemplateIdsAndNames")]
        public async Task<IActionResult> GetPayHeadTemplateIdsAndNames()
        {
            var templates = await _PayRoll_BL.GetPayHeadTemplateIdsAndNames();
            var result = templates.Select(t => new { t.PayHeadTemplateId, t.PayHeadTemplateName , t.Status }).ToList();
            return Ok(result);
        }



        [AllowAnonymous]
        [HttpGet("GetAudit_PayHeadTemplateDetailAsync")]
        public async Task<IActionResult> GetAudit_PayHeadTemplateDetailAsync()
        {
            var templates = await _PayRoll_BL.GetAudit_PayHeadTemplateDetailAsync();
            return Ok(templates);
        }


        [AllowAnonymous]
        [HttpGet("GetAudit_PayHeadTemplateAsync")]
        public async Task<IActionResult> GetAudit_PayHeadTemplateAsync()
        {
            var templates = await _PayRoll_BL.GetAudit_PayHeadTemplateAsync();
            return Ok(templates);
        }





        [HttpPost("CreatePayHeadTemplateCommon")]
        public async Task<IActionResult> CreatePayHeadTemplateCommon([FromBody] PayHeadTemplateCommonDto obj_PayHeadTemplateCommanDto)
        {
            _logger.LogInformation("Entering CreatePayHeadTemplateCommon in Controller with request: {@PayHeadTemplateCommonDto}", obj_PayHeadTemplateCommanDto);
            if (obj_PayHeadTemplateCommanDto == null || !ModelState.IsValid)
                return BadRequest();
            _logger.LogInformation("Entering _PayRoll_BL.CreatePayHeadTemplateCommon ", obj_PayHeadTemplateCommanDto);
            var result = await _PayRoll_BL.CreatePayHeadTemplateCommon(obj_PayHeadTemplateCommanDto);

            if (!result.IsSuccessPayHeadTemplate)
            {
                _logger.LogError("CreatePayHeadTemplateCommon failed. Errors: {@Errors}", result.Errors);
                return BadRequest(new PayHeadTemplateResponseDto { Errors = result.Errors });
            }

            _logger.LogInformation("Successfully CreatePayHeadTemplateCommon in Business Layer for: {@PayHeadTemplateCommonDto}", obj_PayHeadTemplateCommanDto);
            _logger.LogInformation("Exiting CreatePayHeadTemplateCommon in Controller with created details: {@PayHeadTemplateCommonDto}", obj_PayHeadTemplateCommanDto);
            return StatusCode(200);

        }





        [HttpGet("PayHeadTemplateCommanById")]
        public async Task<PayHeadTemplateCommanResponseDto> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        {

            var result = await _PayRoll_BL.PayHeadTemplateCommanById(PayHeadTemplateId);

            return result;
        }





        [AllowAnonymous]
        [HttpGet("PayHeadTemplateListCommon")]
        public async Task<List<PayHeadTemplateCommanResponseDto>> PayHeadTemplateListCommon(Guid? companyBranchId = null)
        {
            var result = await _PayRoll_BL.PayHeadTemplateListCommon(companyBranchId);
            return result;
        }





        [HttpGet("PayHeadTemplateList")]
        public List<PayHeadTemplateDto> PayHeadTemplateList(Guid PayheadtemplateId)
        {
            return _PayRoll_BL.PayHeadTemplateList(PayheadtemplateId);
        }


        [HttpGet("PayHeadTemplateById")]

        public async Task<ActionResult<PayHeadTemplateDto>> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            var payheadTemplateDto = await _PayRoll_BL.PayHeadTemplateById(guidPayHeadTemplateId);
            if (payheadTemplateDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payheadTemplateDto);
        }



        [HttpGet("PayHeadTemplateDetailList")]
        public List<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailList()
        {
            return _PayRoll_BL.PayHeadTemplateDetailList();
        }


        [HttpGet("PayHeadTemplateDetailById")]

        public async Task<ActionResult<PayHeadTemplateFeildResponseDto>> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var payheadTemplateDetailDto = await _PayRoll_BL.PayHeadTemplateDetailById(guidPayHeadTemplateDetailId);
            if (payheadTemplateDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payheadTemplateDetailDto);
        }


        [AllowAnonymous]
        [HttpPut("PayHeadTemplateUpdate")]
        public async Task<ActionResult> PayHeadTemplateUpdate([FromBody] PayHeadTemplateCommonDto payHeadTemplateCommon)
        {
            foreach (var data in payHeadTemplateCommon.payHeadTemplateMapping)
            {
                var PayHeadTemplateMappingId = data.PayHeadTemplateMappingId;
                var payheadtemplatedetail = data.payHeadTemplateDetailsDto;


                foreach (var PayheadDetailId in payheadtemplatedetail)
                {
                    var Id = PayheadDetailId.PayHeadTemplateDetailsId;


                    if (payHeadTemplateCommon.payHeadTemplateDto.PayHeadTemplateId == null && Id == null && PayHeadTemplateMappingId == null || !ModelState.IsValid)
                    {
                        return BadRequest();
                    }
                }
            }
            await _PayRoll_BL.PayHeadTemplateUpdate(payHeadTemplateCommon);
            return NoContent();

        }

        [HttpGet("PayHeadTemplateMappingList")]
        public List<PayHeadTemplateMappingDto> PayHeadTemplateMappingList(Guid PayheadtemplateId)
        {
            return _PayRoll_BL.PayHeadTemplateMappingList(PayheadtemplateId);
        }


        [HttpDelete("DeletePayHeadTemplateMapping")]
        public async Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplatemappingId)
        {
            var PayHeadTemplatemappingToDelet = await _PayRoll_BL.DeletePayHeadTemplateMapping(guidPayHeadTemplatemappingId);

            return PayHeadTemplatemappingToDelet;

        }




        [HttpDelete("DeletePayHeadTemplate")]
        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            var PayHeadTemplateToDelet = await _PayRoll_BL.DeletePayHeadTemplate(guidPayHeadTemplateId);

            return PayHeadTemplateToDelet;

        }
        //PayheadGroupComman...........................x.............................x.........................x..................x

        [HttpGet("PayHeadGroupCommanList")]
        public async Task<List<PayHeadGroupDto>> PayHeadGroupCommanList()
        {
            _logger.LogInformation("PayHeadGroupCommanList in Controller start here..");
            var result = await _PayRoll_BL.PayHeadGroupCommanList();
            _logger.LogInformation("PayHeadGroupCommanList in controller with Response{result}", JsonSerializer.Serialize(result));
            return result;
        }



        [HttpGet("PayHeadGroupCommanListByID")]
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Client)]
        public async Task<ActionResult<PayHeadGroupDto>> PayHeadGroupCommanListByID(Guid guidpayHeadGroupBylId)
        {
            _logger.LogInformation("PayHeadGroupCommanListByID in Controller start here with Request{guidpayHeadGroupBylId}..", guidpayHeadGroupBylId);
            var payHeadGroupDto = await _PayRoll_BL.PayHeadGroupCommanListByID(guidpayHeadGroupBylId);
            if (payHeadGroupDto == null)
            {
                return NotFound("invalid Id");
            }
            _logger.LogInformation("PayHeadGroupCommanListByID request successful. Response: {@PayHeadGroupDto}", payHeadGroupDto);

            return Ok(payHeadGroupDto);
        }




        //    ///PayHeadGroupMapping.................x........................x....................x..........x





        [HttpPost("CreatePayHeadGroupMappingDto")]
        public async Task<IActionResult> CreatePayHeadGroupMappingDto([FromBody] PayHeadGroupMappingDto obj_PayHeadGroupMappingDto)
        {
            if (obj_PayHeadGroupMappingDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadGroupMappingDto(obj_PayHeadGroupMappingDto);


            if (!result.IsSuccessfulPayHeadGroupMapping)
            {

                return BadRequest(new PayHeadGroupMappingResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadGroupMappingList")]
        public List<PayHeadGroupCommanFieldResponseDto> PayHeadGroupMappingList()
        {
            return _PayRoll_BL.PayHeadGroupMappingList();
        }

        [HttpGet("payHeadGroupMappingDtoById")]

        public async Task<ActionResult<PayHeadGroupCommanFieldResponseDto>> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingDto = await _PayRoll_BL.payHeadGroupMappingDtoById(guidpayHeadGroupMappingBylId);
            if (payHeadGroupMappingDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payHeadGroupMappingDto);
        }


        [HttpPut("PayHeadGroupMappingDtoUpdate")]
        public async Task<ActionResult> PayHeadGroupMappingDtoUpdate([FromBody] PayHeadGroupMappingDto payHeadGroupMapping)
        {
            if (payHeadGroupMapping.PayHeadGroupMappingId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadGroupMappingDtoUpdate(payHeadGroupMapping);
            return NoContent();
        }


        [HttpDelete("DeletepayHeadGroupMapping")]
        public async Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMapping = await _PayRoll_BL.DeletepayHeadGroupMapping(guidpayHeadGroupMappingBylId);

            return payHeadGroupMapping;

        }



        ///EmployeeMonthlyPay..................x...................x...................x......................x......................x





        [HttpPost("CreateEmployeeMonthlyPay")]
        public async Task<IActionResult> CreateEmployeeMonthlyPay([FromBody] EmployeeMonthlyPayDto obj_EmployeeMonthlyPayDto)
        {
            if (obj_EmployeeMonthlyPayDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreateEmployeeMonthlyPay(obj_EmployeeMonthlyPayDto);


            if (!result.IsSuccessfulEmployeeMonthlyPay)
            {

                return BadRequest(new EmployeeMonthlyPayResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeMonthlyPayList")]
        public List<EmployeeMonthlyPayDto> EmployeeMonthlyPayList()
        {
            return _PayRoll_BL.EmployeeMonthlyPayList();
        }

        [HttpGet("EmployeeMonthlyPayById")]

        public async Task<ActionResult<EmployeeMonthlyPayDto>> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId)
        {
            var employeeMonthlyPayDto = await _PayRoll_BL.EmployeeMonthlyPayById(guidEmployeeMonthlyPayId);
            if (employeeMonthlyPayDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeMonthlyPayDto);
        }


        [HttpPut("EmployeeMonthlyPayUpdate")]
        public async Task<ActionResult> EmployeeMonthlyPayUpdate([FromBody] EmployeeMonthlyPayDto employeeMonthlyPayDto)
        {
            if (employeeMonthlyPayDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.EmployeeMonthlyPayUpdate(employeeMonthlyPayDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeMonthlyPay")]
        public async Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayToDelet = await _PayRoll_BL.DeleteEmployeeMonthlyPay(guidEmployeeMonthlyPayId);

            return EmployeeMonthlyPayToDelet;

        }




        ///PayHeadGroupDto..................x...................x...................x......................x......................x





        [HttpPost("CreatePayHeadGroup")]
        public async Task<IActionResult> CreatePayHeadGroup([FromBody] PayHeadGroupDto obj_PayHeadGroupDto)
        {
            if (obj_PayHeadGroupDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadGroup(obj_PayHeadGroupDto);


            if (!result.IsSuccessfulPayHeadGroup)
            {

                return BadRequest(new PayHeadGroupResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadGroupList")]
        public List<PayHeadGroupDto> PayHeadGroupList()
        {
            return _PayRoll_BL.PayHeadGroupList();
        }

        [HttpGet("PayHeadGroupById")]

        public async Task<ActionResult<PayHeadGroupDto>> PayHeadGroupById(Guid guidPayHeadGroupById)
        {
            var PayHeadGroupDto = await _PayRoll_BL.PayHeadGroupById(guidPayHeadGroupById);
            if (PayHeadGroupDto == null)
            {
                return NotFound("invalid Id");
            }
            return (PayHeadGroupDto);
        }


        [HttpPut("PayHeadGroupUpdate")]
        public async Task<ActionResult> PayHeadGroupUpdate([FromBody] PayHeadGroupCommanDto payHeadGroupComman)
        {
            if (payHeadGroupComman.PayHeadGroupId == null || payHeadGroupComman.PayHeadGroupMappingId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadGroupUpdate(payHeadGroupComman);
            return NoContent();
        }


        [HttpDelete("DeletePayHeadGroup")]
        public async Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById)
        {
            var DeletePayHeadGroup = await _PayRoll_BL.DeletePayHeadGroup(guidPayHeadGroupById);

            return DeletePayHeadGroup;

        }

        // EmployeeEsiDetail.......................x......................x.........................x..........................x....................................x.................................x................................x

        [HttpPost("CreateEmployeeEsiDetail")]
        public async Task<IActionResult> CreateEmployeeEsiDetail([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {
            if (employeeEsiDetailRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _PayRoll_BL.CreateEmployeeEsiDetail(employeeEsiDetailRequestDto);

            if (!result.IsSuccessfulEmployeeEsiDetail)
            {

                return BadRequest(new EmployeeEsiDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeEsiDetailsList")]
        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            return _PayRoll_BL.EmployeeEsiDetailsList();
        }


        //[HttpGet("EmployeeEsiDetailsById")]

        //public async Task<ActionResult<EmployeeEsiDetailRequestDto>> EmployeeEsiDetailsById(Guid EmployeeID)
        //{
        //    var employeeEsiDetailRequestDto = await _PayRoll_BL.EmployeeEsiDetailsById(EmployeeID);
        //    if (employeeEsiDetailRequestDto == null)
        //    {
        //        return NotFound("invalid Id");
        //    }
        //    return (employeeEsiDetailRequestDto);
        //}


        [HttpGet("EmployeeEsiDetailsById")]
        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid EmployeeId)
        {
            return _PayRoll_BL.EmployeeEsiDetailsById(EmployeeId);
        }


   



        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeeEsiDetailAsync")]
        public async Task<IActionResult> GetAudit_EmployeeEsiDetailAsync()
        {
            var employees = await _PayRoll_BL.GetAudit_EmployeeEsiDetailAsync();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }



        [AllowAnonymous]
        [HttpPut("EmployeeEsiDetailUpdate")]
        public async Task<ActionResult> EmployeeEsiDetailUpdate([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {

            await _PayRoll_BL.EmployeeEsiDetailUpdate(employeeEsiDetailRequestDto);
            return NoContent();
        }



        [HttpDelete("DeleteEmployeeEsiDetail")]
        public async Task<bool> DeleteEmployeeEsiDetail(Guid EmployeeEsiDetailsId)
        {
            var employeeEsiDetailToDelete = await _PayRoll_BL.DeleteEmployeeEsiDetail(EmployeeEsiDetailsId);

            return employeeEsiDetailToDelete;
        }


        // EmployeeCtc......................................x..............................................x..........................................x.....................................x.................x
        [AllowAnonymous]
        [HttpPost("CreateEmployeeCtcComman")]
        public async Task<IActionResult> CreateEmployeeCtcComman([FromBody] EmployeeCtcCommanDto obj_EmployeeCtcCommanDto)
        {
            Log.Information("Entering  CreateEmployeeCtcComman in controller with Request:{EmployeeCtcCommanDto}", obj_EmployeeCtcCommanDto);
            if (obj_EmployeeCtcCommanDto == null || !ModelState.IsValid)
                return BadRequest();
            Log.Information("Entering _PayRoll_BL.CreateEmployeeCtcComman with data: {@EmployeeCtcCommanDto}", obj_EmployeeCtcCommanDto);
            var result = await _PayRoll_BL.CreateEmployeeCtcComman(obj_EmployeeCtcCommanDto);


            if (!result.IsSuccessfulEmployeeCtc)
            {
                Log.Error("Failed to create Employee CTC. Errors: {@Errors}", result.Errors);
                return BadRequest(new EmployeeCtcResponseDto { Errors = result.Errors });
            }

            Log.Information("Successfully created Employee CTC for: {@EmployeeCtcCommanDto}", obj_EmployeeCtcCommanDto);
            Log.Information("Exiting CreateEmployeeCtcComman in Controller with created details: {@EmployeeCtcCommanDto}", obj_EmployeeCtcCommanDto);

            return StatusCode(200);

        }



        [AllowAnonymous]
        [HttpPost("ArchiveEmployeeCTC")]
        public async Task<IActionResult> ArchiveEmployeeCTC()
        {
            try
            {
                await _PayRoll_BL.ArchiveOldCtcAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAllHist_ctcdata")]
        public async Task<IActionResult> GetAllHist_ctcdata()
        {
            try 
            { 
              var data = await _PayRoll_BL.GetAllHist_ctcdata();
                return Ok(data);                   
            }
            catch ( Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("Getemployeectcandhistorydata")]
        public async Task<IActionResult> Getemployeectcandhistorydata()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_EmployeeCtcData();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }





        [AllowAnonymous]
        [HttpPost("ArchiveEmployeeCTCdetails")]
        public async Task<IActionResult> ArchiveEmployeeCTCdetails()
        {
            try
            {
                await _PayRoll_BL.ArchiveOldCtcdetailsAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetAllHist_ctcdetails")]
        public async Task<IActionResult> GetAllHist_ctcdetails()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_ctcdetails();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAllHist_EmployeeCtcDetail")]
        public async Task<IActionResult> GetAllHist_EmployeeCtcDetail()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_EmployeeCtcDetail();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }




        [AllowAnonymous]
        [HttpPost("ArchiveEmployeeSalary")]
        public async Task<IActionResult> ArchiveEmployeeSalary()
        {
            try
            {
                await _PayRoll_BL.ArchiveOldSalaryAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAllHist_Salary")]
        public async Task<IActionResult> GetAllHist_Salary()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_Salary();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [AllowAnonymous]
        [HttpGet("Getdatasalaryandhistory")]
        public async Task<IActionResult> Getdatasalaryandhistory()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_EmployeeSalary();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        

        [AllowAnonymous]
        [HttpPost("ArchiveEmployeeSalarydetails")]
        public async Task<IActionResult> ArchiveEmployeeSalarydetails()
        {
            try
            {
                await _PayRoll_BL.ArchiveOldSalarydetailsAsync();
                return Ok("Archival completed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        
       




        [AllowAnonymous]
        [HttpGet("GetAllHist_Salarydetails")]
        public async Task<IActionResult> GetAllHist_Salarydetails()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllHist_Salarydetails();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

         [AllowAnonymous]
        [HttpGet("GetdataAllHistandsalarydetails")]
        public async Task<IActionResult> GetdataAllHistandsalarydetails()
        {
            try
            {
                var data = await _PayRoll_BL.GetAllEmployeeHist_Salarydetails();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }











        [HttpPost("CreateMultipleEmployeeCtc")]
        public async Task<IActionResult> CreateMultipleEmployeeCtc([FromBody] List<EmployeeCtcCommanDto> obj_EmployeeCtcCommanDtos)
        {
            Log.Information("Entering CreateMultipleEmployeeCtc in Controller with Request: {@EmployeeCtcCommanDtos}", obj_EmployeeCtcCommanDtos);

            if (obj_EmployeeCtcCommanDtos == null || obj_EmployeeCtcCommanDtos.Count == 0)
            {
                return BadRequest(new EmployeeCtcResponseDto
                {
                    IsSuccessfulEmployeeCtc = false,
                    Errors = new List<string> { "No Employee CTC data provided." }
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new EmployeeCtcResponseDto
                {
                    IsSuccessfulEmployeeCtc = false,
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
                });
            }

            var result = await _PayRoll_BL.CreateMultipleEmployeeCtc(obj_EmployeeCtcCommanDtos);

            if (!result.IsSuccessfulEmployeeCtc)
            {
                Log.Error("Failed to create multiple Employee CTC records. Errors: {@Errors}", result.Errors);
                return BadRequest(result); // return full response with errors
            }

            Log.Information("Successfully created multiple Employee CTC records.");
            return Ok(result); // return structured response instead of plain 200
        }





        [HttpGet("EmployeeCtcCommanList")]
        public async Task<ActionResult<List<EmployeeCtcFieldResponse>>> EmployeeCtcCommanList(Guid? companyBranchId = null)
        {
            try
            {
                var result = await _PayRoll_BL.EmployeeCtcCommanList(companyBranchId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("GetEmployeeCtcList")]
        public async Task<IActionResult> GetEmployeeCtcList(Guid? branchId)
        {
            var data = await _PayRoll_BL.GetEmployeeCtcList(branchId);
            return Ok(data);
        }



        [AllowAnonymous]
        [HttpGet("GetBasicAndDAByEmployee")]
        public async Task<IActionResult> GetBasicAndDAByEmployee(Guid employeeId)
        {
            try
            {
                var result = await _PayRoll_BL.GetBasicAndDAByEmployeeAsync(employeeId);

                if (result == null || !result.Any())
                    return NotFound("No Basic or DA record found for this employee.");

                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while fetching Basic and DA details.",
                    Details = ex.Message 
                });
            }
        }



        [HttpGet("EmployeeCtcCommanById")]
        public async Task<ActionResult<EmployeeCtcFieldResponse>> EmployeeCtcCommanById(Guid EmployeeCtcById)
        {
            var employeeCtcFieldResponse = await _PayRoll_BL.EmployeeCtcCommanById(EmployeeCtcById);
            if (employeeCtcFieldResponse == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeCtcFieldResponse);
        }


        [AllowAnonymous]
        [HttpPut("EmployeeCtcUpdateComman")]
        public async Task<ActionResult> EmployeeCtcUpdateComman([FromBody] EmployeeCtcCommanDto employeeCtcCommanDto)
        {

            foreach (var data in employeeCtcCommanDto.employeeCtcDetailRequestDtos)
            {
                var Id = data.EmployeeCtcDetailId;


                if (employeeCtcCommanDto.employeeCtcRequestDto.EmployeeCtcId == null && Id == null || !ModelState.IsValid)
                {
                    return BadRequest();
                }
            }
            await _PayRoll_BL.EmployeeCtcUpdateComman(employeeCtcCommanDto);
            return NoContent();

        }


        [AllowAnonymous]
         [HttpGet("GetAuditemployeectcsAsync")]
        public async Task<IActionResult> GetAuditemployeectcsAsync()
        {
            var employees = await _PayRoll_BL.GetAuditemployeectcsAsync();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }


         [AllowAnonymous]
         [HttpGet("GetAudit_EmployeeCtcDetails")]
        public async Task<IActionResult> GetAudit_EmployeeCtcDetails()
        {
            var employees = await _PayRoll_BL.GetAudit_EmployeeCtcDetails();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }



        [HttpDelete("DeleteEmployeeCtc")]
        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var employeeCtcToDelete = await _PayRoll_BL.DeleteEmployeeCtc(GuidEmployeeId);

            return employeeCtcToDelete;
        }


        [HttpGet("GetEmployeesWithTDS")]
        public async Task<IActionResult> GetEmployeesWithTDS(Guid? companyBranchId = null)
        {
            var employees = await _PayRoll_BL.GetEmployeesWithTDSAsync(companyBranchId);
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }


        [HttpGet("GetEmployeeSalaryByYear")]
        public async Task<ActionResult<TDSSalaryResponseDto>> GetEmployeeSalaryByYear(Guid employeeId, Guid financialYearId)
        {
            
                var salaries = await _PayRoll_BL.GetEmployeeSalaryByYear(employeeId, financialYearId);

                if (salaries == null || salaries.Count == 0)
                {
                    return NotFound("No salary records found for the given employee and financial year.");
                }

                return Ok(salaries);
           
        }



        [HttpPut("UpdateEmployeeTds")]
        public async Task<IActionResult> UpdateEmployeeTds([FromBody] List<UpdateEmployeeTdsDto> requestList)
        {
            if (requestList == null || !requestList.Any())
                return BadRequest(new { message = "Request list cannot be empty." });

            var updatedEmployees = await _PayRoll_BL.UpdateEmployeeTdsAsync(requestList);

            var response = new
            {
                message = "TDS details updated successfully.",
                data = updatedEmployees
            };

            return Ok(response);
        }




        [AllowAnonymous]
        [HttpPost("CheckEmployeesBulk")]
        public async Task<IActionResult> CheckEmployeesBulk([FromBody] EmployeeBasicShortViewDto request)
        {
            if (request?.EmployeeCodes == null || !request.EmployeeCodes.Any())
            {
                return BadRequest("No employee codes provided.");
            }

            var notMatchedCodes = await _PayRoll_BL.CheckEmployeesExistenceAsync(request.EmployeeCodes);

            if (notMatchedCodes.Any())
            {
                return Ok(new
                {
                    Status = false,
                    Message = "Some employee codes do not exist or are inactive.",
                    NotMatchedEmployeeCodes = notMatchedCodes
                });
            }

            return Ok(new
            {
                Status = true,
                Message = "All employee codes are valid and active."
            });
        }





        [AllowAnonymous]
        [HttpGet("employeectccheck")]
        public async Task<IActionResult> employeectccheck(Guid employeeId)
        {

            var data = await _PayRoll_BL.EmployeeCTCExist(employeeId);


            if (data == Guid.Empty)
            {
                return BadRequest("Either ctc has not been defined or that has been set to inactive.");
            }
            return Ok(new { Employeectcid = data });
        }



        [AllowAnonymous]
        [HttpPost("inactive-ctc")]
        public async Task<IActionResult> InactiveCurrentCTC([FromBody] Guid employeeCtcId)
        {
            var resultMessage = await _PayRoll_BL.InactiveCurrentCTC(employeeCtcId);

            if (resultMessage.Contains("successfully"))
            {
                return Ok(new { message = resultMessage });
            }
            else
            {
                return BadRequest(new { message = resultMessage });
            }
        }





        [AllowAnonymous]
        [HttpGet("GetAudit_Audit_EmployeeCtcDetailIdAsync")]
        public async Task<IActionResult> GetAudit_Audit_EmployeeCtcDetailIdAsync(Guid EmployeeCtcDetailId)
        {

            try
            {
                var data = await _PayRoll_BL.GetAudit_Audit_EmployeeCtcDetailIdAsync(EmployeeCtcDetailId);
                return Ok(new { EmployeeCtcDetailId = data });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

          

        [AllowAnonymous]
        [HttpGet("GetAudit_Audit_EmployeeCtcIdAsync")]
        public async Task<IActionResult> GetAudit_Audit_EmployeeCtcIdAsync(Guid Employeectcid)
        {

            try
            {
                var data = await _PayRoll_BL.GetAudit_Audit_EmployeeCtcIdAsync(Employeectcid);

                return Ok(new { EmployeeCtcDetailId = data });
            }
            catch(Exception ex )
            {
                return BadRequest(ex.Message);
            }
        
        }


        [AllowAnonymous]
        [HttpGet("GetAudit_PayHeadTemplatebyidAsync")]
        public async Task<IActionResult> GetAudit_PayHeadTemplatebyidAsync(Guid PayHeadTemplateId)
        {

            try
            {
                var data = await _PayRoll_BL.GetAudit_PayHeadTemplatebyidAsync(PayHeadTemplateId);

                return Ok(new { EmployeeCtcDetailId = data });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAudit_PayHeadTemplatedetailsbyidAsync")]
        public async Task<IActionResult> GetAudit_PayHeadTemplatedetailsbyidAsync(Guid PayHeadTemplateDetailsId)
        {

            try
            {
                var data = await _PayRoll_BL.GetAudit_PayHeadTemplatebyidAsync(PayHeadTemplateDetailsId);

                return Ok(new { EmployeeCtcDetailId = data });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [AllowAnonymous]
        [HttpGet("GetAudit_EmployeeEsiIdAsync")]
        public async Task<IActionResult> GetAudit_EmployeeEsiIdAsync(Guid Id)
        {

            try
            {
                var data = await _PayRoll_BL.GetAudit_EmployeeEsiIdAsync(Id);

                return Ok(new { EmployeeCtcDetailId = data });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }





    }

}

