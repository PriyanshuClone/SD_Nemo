using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {

        private readonly ILoan_BL _Loan_BL;
        public LoanController(ILoan_BL Loan_BL)
        {
            _Loan_BL = Loan_BL;
        }

        [HttpPost("CreateLoanComman")]
        public async Task<IActionResult> CreateLoanComman([FromBody] EmployeeLoanPaymentDto obj_EmployeeLoanPaymentDto)
        {
            if (obj_EmployeeLoanPaymentDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Loan_BL.CreateLoanComman(obj_EmployeeLoanPaymentDto);


            if (!result.IsSuccessfulLoan)
            {

                return BadRequest(new LoanResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        //[HttpPut("LoanUpdateComman")]
        //public async Task<ActionResult> LoanUpdateComman([FromBody] LoanCommanDto loanCommanDto)
        //{
        //    if (loanCommanDto.EmployeeLoanPaymentId == null || loanCommanDto.EmployeeLoanDueId == null || !ModelState.IsValid)
        //    {
        //        return BadRequest();
        //    }
        //    await _Loan_BL.LoanUpdateComman(loanCommanDto);
        //    return NoContent();
        //}


        

        [HttpPut("LoanUpdateComman")]
        public async Task<ActionResult> LoanUpdateComman([FromBody] EmployeeLoanPaymentDto employeeLoanPaymentDto)
        {
            if (employeeLoanPaymentDto == null || !ModelState.IsValid)
            {
                return BadRequest("Invalid request data.");
            }

            foreach (var dataDto in employeeLoanPaymentDto.EmployeeLoanDueFieldDtos)
            {
                var EmployeeLoanDueId = dataDto.EmployeeLoanDueId;

                if (employeeLoanPaymentDto.EmployeeLoanPaymentId == null && EmployeeLoanDueId == null || !ModelState.IsValid)
                {
                    return BadRequest("Invalid data in loan due fields.");
                }
            }

            LoanResponse loanResponse = await _Loan_BL.LoanUpdateComman(employeeLoanPaymentDto);

            if (loanResponse == null || !loanResponse.IsSuccessfulLoan)
            {
                throw new Exception("Failed to update loan details.");
            }

            return Ok(new { message = "Loan details updated successfully." });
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
        public List<LoanFieldResponse> LoanList()
        {
            return _Loan_BL.LoanList();
        }

        [HttpGet("LoanListByBranchId")]
        public List<LoanFieldResponse> LoanListByBranchId(Guid branchId)
        {
            return _Loan_BL.LoanListByBranchId(branchId);
        }

        [HttpGet("LoanById")]

        public async Task<ActionResult<LoanFieldResponse>> LoanById(Guid guidLoanId)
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
            if (loanDto.LoanId == null || !ModelState.IsValid)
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

       


        [HttpPut("EmployeeLoanPaymentUpdate")]
        public async Task<ActionResult> EmployeeLoanPaymentUpdate([FromBody] EmployeeLoanPaymentDto employeeLoanPaymentDto)
        {
            if (employeeLoanPaymentDto.EmployeeLoanPaymentId == null || !ModelState.IsValid)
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

        //EmployeeLoanDue...............x........................x...........................x...............................x



        [HttpGet("EmployeeLoanPaymentList")]
        public List<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymnetList()
        {
            return _Loan_BL.EmployeeLoanPaymnetList();
        }

        [HttpGet("EmployeeLoanPaymentListByEmployeeID")]
        public async Task<ActionResult<List<EmployeeLoanPaymentFieldResponse>>> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeId)
        {
            var result = await _Loan_BL.EmployeeLoanPaymentListByEmployeeID(EmployeeId);
            return Ok(result);
        }



        [HttpGet("EmployeeLoanPaymentByID")]

        public async Task<ActionResult<EmployeeLoanPaymentFieldResponse>> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymentId)
        {
            var EmployeeLoanPaymentById = await _Loan_BL.EmployeeLoanPaymentByID(guidEmployeeLoanPaymentId);
            if (EmployeeLoanPaymentById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanPaymentById);
        }






        [HttpGet("EmployeeLoandueByID")]
        public async Task<ActionResult<EmployeeLoanPaymentFieldResponse>> EmployeeLoandueByID(Guid EmployeeLoanDueId)
        {
            var EmployeeLoanPaymentById = await _Loan_BL.EmployeeLoandueByID(EmployeeLoanDueId);
            if (EmployeeLoanPaymentById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanPaymentById);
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
        public List<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryDtoList()
        {
            return _Loan_BL.EmployeeLoanRecoveryDtoList();
        }

        [HttpGet("EmployeeLoanRecoveryById")]

        public async Task<ActionResult<EmployeeLoanRecoveryFieldResponse>> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {
            var EmployeeLoanRecoverytById = await _Loan_BL.EmployeeLoanRecoveryById(guidEmployeeLoanRecoveryId);
            if (EmployeeLoanRecoverytById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanRecoverytById);
        }


        [HttpGet("EmployeeLoanRecoverydueById")]

        public async Task<ActionResult<EmployeeLoanRecoveryFieldResponse>> EmployeeLoanRecoverydueById(Guid guiddueid)
        {
            var EmployeeLoanRecoverytById = await _Loan_BL.EmployeeLoanRecoverydueById(guiddueid);
            if (EmployeeLoanRecoverytById == null)
            {
                return NotFound("invalid Id");
            }
            return (EmployeeLoanRecoverytById);
        }




        [HttpPut("EmployeeLoanRecoveryUpdate")]
        public async Task<ActionResult> EmployeeLoanRecoveryUpdate([FromBody] EmployeeLoanRecoveryDto employeeLoanRecoveryDto)
        {
            if (employeeLoanRecoveryDto.EmployeeLoanRecoveryId == null || !ModelState.IsValid)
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


        ///employeeloanrequest---- <summary>


        [HttpPost("CreateEmployeeLoanRequest")]
        public async Task<IActionResult> CreateEmployeeLoanRequest([FromBody] EmployeeloanReqestDto Requestdto)
        {
            if (Requestdto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Loan_BL.CreateEmployeeLoanRequest(Requestdto);


            if (!result.IsSuccessfulEmployeeLoanPaymentResponse)
            {

                return BadRequest(new EmployeeLoanPaymentResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("EmployeeLoanRequestList")]
        public List<EmployeeloanResponseDto> EmployeeLoanRequestList()
        {
            return _Loan_BL.EmployeeLoanRequestList();
        }



        [HttpGet("EmployeeLoanrequestListByEmployeeID")]
        public List<EmployeeloanResponseDto> EmployeeLoanrequestListByEmployeeID(Guid EmployeeID)
        {
            return _Loan_BL.EmployeeLoanrequestListByEmployeeID(EmployeeID);
        }



        [HttpPut("UpdateLoanRequestStatus")]
        public async Task<IActionResult> UpdateLoanRequestStatus(Guid id, [FromBody] string status)
        {
            bool updated = await _Loan_BL.UpdateLoanRequestStatusAsync(id, status);

            if (!updated)
            {
                return NotFound(new { message = "Loan request not found or update failed." });
            }

            return Ok(new { message = "Loan request status updated successfully." });
        }


        ///manager/

        [HttpGet("GetLoanRequestsByManager")]
        public async Task<IActionResult> GetLoanRequestsByManager(Guid managerId)
        {
            var result = await _Loan_BL.GetLoanRequestsByManagerIdAsync(managerId);

            if (result == null || !result.Any())
            {
                return NotFound(new { message = "No pending loan requests found for this manager." });
            }

            return Ok(result);
        }

        [HttpGet("GetLoanRequestById")]
        public async Task<IActionResult> GetLoanRequestById(Guid requestId)
        {
            var result = await _Loan_BL.GetLoanRequestByIdAsync(requestId);

            if (result == null)
            {
                return NotFound("Loan request not found.");
            }

            return Ok(result);
        }



        [HttpGet("GetAllloanAction")]
        public async Task<IActionResult> GetAllloanAction()
        {
            var result = await _Loan_BL.GetAllLoanAction();
            return Ok(result);
        }





    }
}
