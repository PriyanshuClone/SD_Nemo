using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {

        private readonly ILoan_BL _Loan_BL;
        public LoanController(ILoan_BL Loan_BL)
        {
            _Loan_BL = Loan_BL;
        }

        [HttpPost("CreateLoan")]
        public async Task<IActionResult> CreateLoan([FromBody] LoanDto obj_LoanDto)
        {
            if (obj_LoanDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Loan_BL.CreateLoan(obj_LoanDto);


            if (!result.IsSuccessfulLoan)
            {

                return BadRequest(new LoanResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("LoanList")]
        public List<LoanDto> LoanList()
        {
            return _Loan_BL.LoanList();
        }

        [HttpGet("LoanById")]

        public async Task<ActionResult<LoanDto>> LoanById(Guid guidLoanId)
        {
            var loanById = await _Loan_BL.LoanById(guidLoanId);
            if (loanById == null)
            {
                return NotFound("invalid Id");
            }
            return (loanById);
        }


        [HttpPut("LoanUpdate")]
        public async Task<ActionResult> LoanUpdate([FromBody] LoanDto loanDto)
        {
            if (loanDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Loan_BL.LoanUpdate(loanDto);
            return NoContent();
        }


        [HttpDelete("DeleteLoan")]
        public async Task<bool> DeleteLoan(Guid guidLoanId)
        {
            var LoanToDelet = await _Loan_BL.DeleteLoan(guidLoanId );

            return LoanToDelet;

        }


        ////employeeloanpayment.................x..........................x....................x.................x..........x


        [HttpPost("CreateEmployeeLoanPayment")]
        public async Task<IActionResult> CreateEmployeeLoanPayment([FromBody] EmployeeLoanPaymentDto obj_EmployeeLoanPaymentDto)
        {
            if (obj_EmployeeLoanPaymentDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Loan_BL.CreateEmployeeLoanPayment(obj_EmployeeLoanPaymentDto);


            if (!result.IsSuccessfulEmployeeLoanPaymentResponse)
            {

                return BadRequest(new EmployeeLoanPaymentResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeLoanPaymentDtoList")]
        public List<EmployeeLoanPaymentDto> EmployeeLoanPaymentDtoList()
        {
            return _Loan_BL.EmployeeLoanPaymentDtoList();
        }

        [HttpGet("EmployeeLoanPaymentById")]

        public async Task<ActionResult<EmployeeLoanPaymentDto>> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId)
        {
            var EmployeeLoanPaymentById = await _Loan_BL.EmployeeLoanPaymentById(guidEmployeeLoanPaymentId);
            if (EmployeeLoanPaymentById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanPaymentById);
        }


        [HttpPut("EmployeeLoanPaymentUpdate")]
        public async Task<ActionResult> EmployeeLoanPaymentUpdate([FromBody] EmployeeLoanPaymentDto employeeLoanPaymentDto)
        {
            if (employeeLoanPaymentDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Loan_BL.EmployeeLoanPaymentUpdate(employeeLoanPaymentDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeLoanPayment")]
        public async Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId)
        {
            var EmployeeLoanPaymentToDelet = await _Loan_BL.DeleteEmployeeLoanPayment(guidEmployeeLoanPaymentId);

            return EmployeeLoanPaymentToDelet;

        }


        ////EmployeeLoanRecovery...........x....................x.......................x...................x.................x



        [HttpPost("CreateEmployeeLoanRecovery")]
        public async Task<IActionResult> CreateEmployeeLoanRecovery([FromBody] EmployeeLoanRecoveryDto obj_EmployeeLoanRecoveryDto)
        {
            if (obj_EmployeeLoanRecoveryDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Loan_BL.CreateEmployeeLoanRecovery(obj_EmployeeLoanRecoveryDto);


            if (!result.IsSuccessfulEmployeeLoanRecoveryResponse)
            {

                return BadRequest(new EmployeeLoanRecoveryResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeLoanRecoveryDtoList")]
        public List<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryDtoList()
        {
            return _Loan_BL.EmployeeLoanRecoveryDtoList();
        }

        [HttpGet("EmployeeLoanRecoveryById")]

        public async Task<ActionResult<EmployeeLoanRecoveryDto>> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {
            var EmployeeLoanRecoverytById = await _Loan_BL.EmployeeLoanRecoveryById(guidEmployeeLoanRecoveryId);
            if (EmployeeLoanRecoverytById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanRecoverytById);
        }


        [HttpPut("EmployeeLoanRecoveryUpdate")]
        public async Task<ActionResult> EmployeeLoanRecoveryUpdate([FromBody] EmployeeLoanRecoveryDto employeeLoanRecoveryDto)
        {
            if (employeeLoanRecoveryDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Loan_BL.EmployeeLoanRecoveryUpdate(employeeLoanRecoveryDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeLoanRecovery")]
        public async Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId)
        {
            var EmployeeLoanRecoveryToDelet = await _Loan_BL.DeleteEmployeeLoanRecovery(guidEmployeeLoanRecoveryId);

            return EmployeeLoanRecoveryToDelet;

        }


    }
}
