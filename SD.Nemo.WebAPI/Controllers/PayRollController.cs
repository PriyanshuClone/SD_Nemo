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
