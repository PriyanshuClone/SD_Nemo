using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeTaxController: ControllerBase
    {
        private readonly I_IncomeTax_BL _IncomeTax_BL;
        public IncomeTaxController(I_IncomeTax_BL IncomeTax_BL)
        {
            _IncomeTax_BL = IncomeTax_BL;
        }

        // House Rent

        [HttpPost("CreateItHouseRent")]
        public async Task<IActionResult> CreateItHouseRent([FromBody] ItHouseRentRequestDto itHouseRentRequestDto)
        {
            if (itHouseRentRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _IncomeTax_BL.CreateItHouseRent(itHouseRentRequestDto);

            if (!result.IsSuccessfulItHouseRent)
            {
                return BadRequest(new ItHouseRentResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ItHouseRentList")]
        public List<ItHouseRentRequestDto> ItHouseRentList()
        {
            return _IncomeTax_BL.ItHouseRentList();
        }


        [HttpGet("ItHouseRentById")]
        public async Task<ActionResult<ItHouseRentRequestDto>> ItHouseRentById(Guid GuidItHouseRentId)
        {
            var itHouseRentRequestDto = await _IncomeTax_BL.ItHouseRentById(GuidItHouseRentId);
            if (itHouseRentRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itHouseRentRequestDto);
        }

        [HttpPut("ItHouseRentUpdate")]
        public async Task<ActionResult> ItHouseRentUpdate([FromBody] ItHouseRentRequestDto itHouseRentRequestDto)
        {
            await _IncomeTax_BL.ItHouseRentUpdate(itHouseRentRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteItHouseRent")]
        public async Task<bool> DeleteItHouseRent(Guid GuidItHouseRentId)
        {
            var ItHouseRentToDelete = await _IncomeTax_BL.DeleteItHouseRent(GuidItHouseRentId);

            return ItHouseRentToDelete;
        }

        // Home Loan Repayment

        [HttpPost("CreateItHomeLoanRepayment")]
        public async Task<IActionResult> CreateItHomeLoanRepayment([FromBody] ItHomeLoanRepaymentRequestDto ithomeLoanRepaymentRequestDto)
        {
            if (ithomeLoanRepaymentRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _IncomeTax_BL.CreateItHomeLoanRepayment(ithomeLoanRepaymentRequestDto);

            if (!result.IsSuccessfulItHomeLoanRepayment)
            {
                return BadRequest(new ItHomeLoanRepaymentResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ItHomeLoanRepaymentList")]
        public List<ItHomeLoanRepaymentRequestDto> ItHomeLoanRepaymentList()
        {
            return _IncomeTax_BL.ItHomeLoanRepaymentList();
        }


        [HttpGet("ItHomeLoanRepaymentById")]
        public async Task<ActionResult<ItHomeLoanRepaymentRequestDto>> ItHomeLoanRepaymentById(Guid GuidItHomeLoanRepaymentId)
        {
            var itHomeLoanRepaymentRequestDto = await _IncomeTax_BL.ItHomeLoanRepaymentById(GuidItHomeLoanRepaymentId);
            if (itHomeLoanRepaymentRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itHomeLoanRepaymentRequestDto);
        }

        [HttpPut("ItHomeLoanRepaymentUpdate")]
        public async Task<ActionResult> ItHomeLoanRepaymentUpdate([FromBody] ItHomeLoanRepaymentRequestDto ithomeLoanRepaymentRequestDto)
        {
            await _IncomeTax_BL.ItHomeLoanRepaymentUpdate(ithomeLoanRepaymentRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteItHomeLoanRepayment")]
        public async Task<bool> DeleteItHomeLoanRepayment(Guid GuidItHomeLoanRepaymentId)
        {
            var itHomeLoanRepaymentToDelete = await _IncomeTax_BL.DeleteItHomeLoanRepayment(GuidItHomeLoanRepaymentId);

            return itHomeLoanRepaymentToDelete;
        }


        // Rental Income


        [HttpPost("CreateItRentalIncome")]
        public async Task<IActionResult> CreateItRentalIncome([FromBody] ItRentalIncomeRequestDto itRentalIncomeRequestDto)
        {
            if (itRentalIncomeRequestDto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _IncomeTax_BL.CreateItRentalIncome(itRentalIncomeRequestDto);

            if (!result.IsSuccessfulItRentalIncome)
            {
                return BadRequest(new ItRentalIncomeResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);
        }

        [HttpGet("ItRentalIncomeList")]
        public List<ItRentalIncomeRequestDto> ItRentalIncomeList()
        {
            return _IncomeTax_BL.ItRentalIncomeList();
        }


        [HttpGet("ItRentalIncomeById")]
        public async Task<ActionResult<ItRentalIncomeRequestDto>> ItRentalIncomeById(Guid GuidItRentalIncomeId)
        {
            var itRentalIncomeRequestDto = await _IncomeTax_BL.ItRentalIncomeById(GuidItRentalIncomeId);
            if (itRentalIncomeRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itRentalIncomeRequestDto);
        }

        [HttpPut("ItRentalIncomeUpdate")]
        public async Task<ActionResult> ItRentalIncomeUpdate([FromBody] ItRentalIncomeRequestDto itRentalIncomeRequestDto)
        {
            await _IncomeTax_BL.ItRentalIncomeUpdate(itRentalIncomeRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteItRentalIncome")]
        public async Task<bool> DeleteItRentalIncome(Guid GuidItRentalIncomeId)
        {
            var itRentalIncomeToDelete = await _IncomeTax_BL.DeleteItRentalIncome(GuidItRentalIncomeId);

            return itRentalIncomeToDelete;
        }
    }
}
