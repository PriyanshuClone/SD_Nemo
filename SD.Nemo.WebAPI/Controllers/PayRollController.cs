using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayRollController : ControllerBase
    {
        private static IPayRoll_BL _payroll_BL;
        public PayRollController(IPayRoll_BL payroll_BL)
        {
            _payroll_BL = payroll_BL;
        }

        // EmployeeEsiDetail

        [HttpPost("CreateEmployeeEsiDetail")]
        public async Task<IActionResult> CreateEmployeeEsiDetail([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {
            if (employeeEsiDetailRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeEsiDetail(employeeEsiDetailRequestDto);

            if (!result.IsSuccessfulEmployeeEsiDetail)
            {

                return BadRequest(new EmployeeEsiDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeEsiDetailsList")]
        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            return _payroll_BL.EmployeeEsiDetailsList();
        }


        [HttpGet("EmployeeEsiDetailsById")]

        public async Task<ActionResult<EmployeeEsiDetailRequestDto>> EmployeeEsiDetailsById(Guid GuidEmployeeId)
        {
            var employeeEsiDetailRequestDto = await _payroll_BL.EmployeeEsiDetailsById(GuidEmployeeId);
            if (employeeEsiDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeEsiDetailRequestDto);
        }

        [HttpPut("EmployeeEsiDetailUpdate")]
        public async Task<ActionResult> EmployeeEsiDetailUpdate([FromBody] EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto)
        {

            await _payroll_BL.EmployeeEsiDetailUpdate(employeeEsiDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeEsiDetail")]
        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeId)
        {
            var employeeEsiDetailToDelete = await _payroll_BL.DeleteEmployeeEsiDetail(GuidEmployeeId);

            return employeeEsiDetailToDelete;
        }


        // EmployeeCtc


        [HttpPost("CreateEmployeeCtc")]
        public async Task<IActionResult> CreateEmployeeCtc([FromBody] EmployeeCtcRequestDto employeeCtcRequestDto)
        {
            if (employeeCtcRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeCtc(employeeCtcRequestDto);

            if (!result.IsSuccessfulEmployeeCtc)
            {

                return BadRequest(new EmployeeCtcResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeCtcList")]
        public List<EmployeeCtcRequestDto> EmployeeCtcList()
        {
            return _payroll_BL.EmployeeCtcList();
        }


        [HttpGet("EmployeeCtcById")]
        public async Task<ActionResult<EmployeeCtcRequestDto>> EmployeeCtcById(Guid GuidEmployeeId)
        {
            var employeeCtcRequestDto = await _payroll_BL.EmployeeCtcById(GuidEmployeeId);
            if (employeeCtcRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeCtcRequestDto);
        }

        [HttpPut("EmployeeCtcUpdate")]
        public async Task<ActionResult> EmployeeCtcUpdate([FromBody] EmployeeCtcRequestDto employeeCtcRequestDto)
        {

            await _payroll_BL.EmployeeCtcUpdate(employeeCtcRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeCtc")]
        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var employeeCtcToDelete = await _payroll_BL.DeleteEmployeeCtc(GuidEmployeeId);

            return employeeCtcToDelete;
        }

        // EmployeeCtcDetail

        [HttpPost("CreateEmployeeCtcDetail")]
        public async Task<IActionResult> CreateEmployeeCtcDetail([FromBody] EmployeeCtcDetailRequestDto employeeCtcDetailRequestDto)
        {
            if (employeeCtcDetailRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeCtcDetail(employeeCtcDetailRequestDto);

            if (!result.IsSuccessfulEmployeeCtcDetail)
            {

                return BadRequest(new EmployeeCtcDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeCtcDetailList")]
        public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        {
            return _payroll_BL.EmployeeCtcDetailList();
        }


        [HttpGet("EmployeeCtcDetailById")]
        public async Task<ActionResult<EmployeeCtcDetailFeildResponseDto>> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            var employeeCtcDetailRequestDto = await _payroll_BL.EmployeeCtcDetailById(GuidEmployeeId);
            if (employeeCtcDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeCtcDetailRequestDto);
        }

        [HttpPut("EmployeeCtcDetailUpdate")]
        public async Task<ActionResult> EmployeeCtcDetailUpdate([FromBody] EmployeeCtcDetailRequestDto employeeCtcDetailRequestDto)
        {

            await _payroll_BL.EmployeeCtcDetailUpdate(employeeCtcDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeCtcDetail")]
        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var employeeCtcDetailToDelete = await _payroll_BL.DeleteEmployeeCtcDetail(GuidEmployeeId);

            return employeeCtcDetailToDelete;
        }


        // CtcCommon

        //[HttpPost("CreateEmployeeCtcCommon")]
        //public async Task<IActionResult> CreateEmployeeCtcCommon([FromBody] CtcCommon employeeCtcRequestDto)
        //{
        //    if (employeeCtcRequestDto == null || !ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var result = await _payroll_BL.CreateEmployeeCtcCommon(employeeCtcRequestDto);

        //    //if (!result.IsSuccessfulEmployeeCtc)
        //    //{

        //    //    return BadRequest(new EmployeeCtcResponseDto { Errors = result.Errors });
        //    //}

        //    return StatusCode(200);
        //}

        

        // EmployeeAllowedLeaves

        [HttpPost("CreateEmployeeAllowedLeaves")]
        public async Task<IActionResult> CreateEmployeeAllowedLeaves([FromBody] EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto)
        {
            if (employeeAllowedLeavesRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeAllowedLeaves(employeeAllowedLeavesRequestDto);

            if (!result.IsSuccessfulEmployeeAllowedLeaves)
            {

                return BadRequest(new EmployeeAllowedLeavesResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("CreateEmployeeAllowedLeavesList")]
        public List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList()
        {
            return _payroll_BL.EmployeeAllowedLeavesList();

        }


        [HttpGet("EmployeeAllowedLeavesById")]

        public async Task<ActionResult<EmployeeAllowedLeavesRequestDto>> EmployeeAllowedLeavesById(Guid EmployeeAllowedLeavesId)
        {
            var employeeAllowedLeavesRequestDto = await _payroll_BL.EmployeeAllowedLeavesById(EmployeeAllowedLeavesId);
            if (employeeAllowedLeavesRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeAllowedLeavesRequestDto);
        }

        [HttpPut("EmployeeAllowedLeavesUpdate")]
        public async Task<ActionResult> EmployeeAllowedLeavesUpdate([FromBody] EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto)
        {

            await _payroll_BL.EmployeeAllowedLeavesUpdate(employeeAllowedLeavesRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeAllowedLeaves")]
        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid EmployeeAllowedLeavesId)
        {
            var employeeAllowedLeavesToDelete = await _payroll_BL.DeleteEmployeeAllowedLeaves(EmployeeAllowedLeavesId);

            return employeeAllowedLeavesToDelete;
        }


        // EmployeeLeavesTaken



        [HttpPost("CreateEmployeeLeavesTaken")]
        public async Task<IActionResult> CreateEmployeeLeavesTaken([FromBody] EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto)
        {
            if (employeeLeavesTakenRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _payroll_BL.CreateEmployeeLeavesTaken(employeeLeavesTakenRequestDto);

            if (!result.IsSuccessfulEmployeeLeavesTaken)
            {
                return BadRequest(new EmployeeLeavesTakenResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("EmployeeLeavesTakenList")]
        public List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList()
        {
            return _payroll_BL.EmployeeLeavesTakenList();

        }



        [HttpGet("EmployeeLeavesTakenById")]

        public async Task<ActionResult<EmployeeLeavesTakenRequestDto>> EmployeeLeavesTakenById(Guid EmployeeLeavesTakenId)
        {
            var employeeLeavesTakenRequestDto = await _payroll_BL.EmployeeLeavesTakenById(EmployeeLeavesTakenId);
            if (employeeLeavesTakenRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeLeavesTakenRequestDto);
        }


        [HttpPut("EmployeeLeavesTakenUpdate")]
        public async Task<ActionResult> EmployeeLeavesTakenUpdate([FromBody] EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto)
        {

            await _payroll_BL.EmployeeLeavesTakenUpdate(employeeLeavesTakenRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeLeavesTaken")]
        public async Task<bool> DeleteEmployeeLeavesTaken(Guid EmployeeLeavesTakenId)
        {
            var employeeLeavesTakenToDelete = await _payroll_BL.DeleteEmployeeLeavesTaken(EmployeeLeavesTakenId);

            return employeeLeavesTakenToDelete;
        }

        

        private readonly IPayRoll_BL _PayRoll_BL;
        public PayRollController(IPayRoll_BL PayRoll_BL)
        {
            _PayRoll_BL = PayRoll_BL;
        }

        [HttpPost("CreatePayHead")]
        public async Task<IActionResult> CreatePayHead([FromBody] PayHeadDto obj_PayHeadDto)
        {
            if (obj_PayHeadDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHead(obj_PayHeadDto);


            if (!result.IsSuccessfulPayHead)
            {

                return BadRequest(new PayHeadResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadList")]
        public List<PayHeadDto> PayHeadList()
        {
            return _PayRoll_BL.PayHeadList();
        }

        [HttpGet("PayHeadById")]

        public async Task<ActionResult<PayHeadDto>> PayHeadById(Guid guidPayHeadId)
        {
            var payheadDto = await _PayRoll_BL.PayHeadById(guidPayHeadId);
            if (payheadDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payheadDto);
        }


        [HttpPut("PayHeadUpdate")]
        public async Task<ActionResult> PayHeadUpdate([FromBody] PayHeadDto payHeadDto)
        {
            if (payHeadDto.PayHeadId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadUpdate(payHeadDto);
            return NoContent();
        }


        [HttpDelete("DeletePayHead")]
        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            var PayHeadToDelet = await _PayRoll_BL.DeletePayHead(guidPayHeadId);

            return PayHeadToDelet;

        }


        /// PayHeadTemplate........................x..............x............x............x....




        [HttpPost("CreatePayHeadTemplate")]
        public async Task<IActionResult> CreatePayHeadTemplate([FromBody] PayHeadTemplateDto obj_PayHeadTemplateDto)
        {
            if (obj_PayHeadTemplateDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadTemplate(obj_PayHeadTemplateDto);


            if (!result.IsSuccessPayHeadTemplate)
            {

                return BadRequest(new PayHeadTemplateResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadTemplateList")]
        public List<PayHeadTemplateDto> PayHeadTemplateList()
        {
            return _PayRoll_BL.PayHeadTemplateList();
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


        [HttpPut("PayHeadTemplateUpdate")]
        public async Task<ActionResult> PayHeadTemplateUpdate([FromBody] PayHeadTemplateDto payHeadTemplateDto)
        {
            if (payHeadTemplateDto.PayHeadTemplateId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadTemplateUpdate(payHeadTemplateDto);
            return NoContent();
        }


        [HttpDelete("DeletePayHeadTemplate")]
        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            var PayHeadTemplateToDelet = await _PayRoll_BL.DeletePayHeadTemplate(guidPayHeadTemplateId);

            return PayHeadTemplateToDelet;

        }


        //    ///PayHeadTemplateDetail.................x........................x....................x..........x





        [HttpPost("CreatePayHeadTemplateDetail")]
        public async Task<IActionResult> CreatePayHeadTemplateDetail([FromBody] PayHeadTemplateDetailDto obj_PayHeadTemplateDetailDto)
        {
            if (obj_PayHeadTemplateDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadTemplateDetail(obj_PayHeadTemplateDetailDto);


            if (!result.IsSuccessPayHeadTemplateDetail)
            {

                return BadRequest(new PayHeadTemplateDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadTemplateDetailList")]
        public List<PayHeadTemplateDetailDto> PayHeadTemplateDetailList()
        {
            return _PayRoll_BL.PayHeadTemplateDetailList();
        }

        [HttpGet("PayHeadTemplateDetailById")]

        public async Task<ActionResult<PayHeadTemplateDetailDto>> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var payheadTemplateDetailDto = await _PayRoll_BL.PayHeadTemplateDetailById(guidPayHeadTemplateDetailId);
            if (payheadTemplateDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payheadTemplateDetailDto);
        }


        [HttpPut("PayHeadTemplateDetailUpdate")]
        public async Task<ActionResult> PayHeadTemplateDetailUpdate([FromBody] PayHeadTemplateDetailDto payHeadTemplateDetail)
        {
            if (payHeadTemplateDetail.PayHeadTemplateDetailsId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadTemplateDetailUpdate(payHeadTemplateDetail);
            return NoContent();
        }


        [HttpDelete("DeletePayHeadTemplateDetail")]
        public async Task<bool> DeletePayHeadTemplateDetail(Guid guidPayHeadTemplateDetailId)
        {
            var PayHeadTemplateToDelet = await _PayRoll_BL.DeletePayHeadTemplateDetail(guidPayHeadTemplateDetailId);

            return PayHeadTemplateToDelet;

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




        ///PayHeadDeduction..................x...................x...................x......................x......................x





        [HttpPost("CreatePayHeadDeduction")]
        public async Task<IActionResult> CreatePayHeadDeduction([FromBody] PayHeadDeductionDto obj_PayHeadDeductionDtoo)
        {
            if (obj_PayHeadDeductionDtoo == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _PayRoll_BL.CreatePayHeadDeduction(obj_PayHeadDeductionDtoo);


            if (!result.IsSuccessfulPayHeadDeduction)
            {

                return BadRequest(new PayHeadDeductionResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("PayHeadDeductionList")]
        public List<PayHeadDeductionDto> PayHeadDeductionList()
        {
            return _PayRoll_BL.PayHeadDeductionList();
        }

        [HttpGet("PayHeadDeductionById")]

        public async Task<ActionResult<PayHeadDeductionDto>> PayHeadDeductionById(Guid guidPayHeadDeductionId)
        {
            var payHeadDeductionDto = await _PayRoll_BL.PayHeadDeductionById(guidPayHeadDeductionId);
            if (payHeadDeductionDto == null)
            {
                return NotFound("invalid Id");
            }
            return (payHeadDeductionDto);
        }


        [HttpPut("PayHeadDeductionUpdate")]
        public async Task<ActionResult> PayHeadDeductionUpdate([FromBody] PayHeadDeductionDto payHeadDeductionDto)
        {
            if (payHeadDeductionDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _PayRoll_BL.PayHeadDeductionUpdate(payHeadDeductionDto);
            return NoContent();
        }


        [HttpDelete("DeletePayHeadDeduction")]
        public async Task<bool> DeletePayHeadDeduction(Guid guidPayHeadDeductionId)
        {
            var PayHeadDeductionToDelet = await _PayRoll_BL.DeletePayHeadDeduction(guidPayHeadDeductionId);

            return PayHeadDeductionToDelet;

        }




    }
}
