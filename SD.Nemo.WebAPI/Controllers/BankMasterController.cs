using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BankMasterController : ControllerBase
    {
        private readonly IBankMaster_BL _BankMaster_BL;
        private readonly ILogger<BankMasterController> _logger;
        public BankMasterController(IBankMaster_BL bankMaster_BL, ILogger<BankMasterController> logger)
        {
            _BankMaster_BL = bankMaster_BL;
            _logger = logger;
        }

        [HttpPost("CreateBankMaster")]
        public async Task<IActionResult> CreateBankMaster([FromBody] BankMasterDto obj_BankMasterDto)
        {

            _logger.LogInformation("CreateBankMaster in controller with Request{BankMasterDto}", obj_BankMasterDto);
            if (obj_BankMasterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _BankMaster_BL.CreateBankMaster(obj_BankMasterDto);


            if (!result.IsSuccessfulEmployeeBankDetail)
            {
                _logger.LogError("failed to create data {result.Errors}", result.Errors);
                return BadRequest(new EmployeeBankDetailResponseDto { Errors = result.Errors });
            }

            _logger.LogError("CreateBankMaster in controller with Response{result}", result);
            return Ok(result);
            //return StatusCode(200);

        }

        [HttpGet("BankMasterList")]
        public List<BankMasterFieldResponseDto> BankMasterList()
        {
            _logger.LogInformation(" BankMasterList in controller start here..");
            var result = _BankMaster_BL.BankMasterList();
            _logger.LogInformation(" BankMasterList in controller end here..");

            return result;
        }

        [HttpGet("BankMasterById")]

        public async Task<ActionResult<BankMasterFieldResponseDto>> BankMasterById(Guid BankMasterId)
        {
            _logger.LogInformation("BankMasterById in controller with Request{BankMasterId}", BankMasterId);
            var BankMasterRequestDto = await _BankMaster_BL.BankMasterById(BankMasterId);
            if (BankMasterRequestDto == null)
            {
                _logger.LogError("failed to fetch{ BankMasterId}", BankMasterId);
                return NotFound("invalid Id");
            }

            _logger.LogInformation("BankMasterById in controller with Response{BankMasterRequestDto}", BankMasterRequestDto);
            return (BankMasterRequestDto);
        }


        [HttpPut("UpdateBankMaster")]
        public async Task<ActionResult> UpdateBankMaster([FromBody] BankMasterDto bankMasterDto)
        {
            _logger.LogInformation("UpdateBankMaster in controller with Request{BankMasterDto}", bankMasterDto);
            if (bankMasterDto.BankMasterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _BankMaster_BL.UpdateBankMaster(bankMasterDto);
            _logger.LogInformation("succesfully UpdateBankMaster controller");

            return NoContent();
        }


        [HttpDelete("DeleteBankMaster")]
        public async Task<bool> DeleteBankMaster(Guid BankMasterId)
        {
            _logger.LogInformation("DeleteBankMaster in controller {BankMasterId}", BankMasterId);
            var BankMasterToDelet = await _BankMaster_BL.DeleteBankMaster(BankMasterId);

            _logger.LogInformation("DeleteBankMaster in controller {BankMasterId}", BankMasterId);

            return BankMasterToDelet;

        }

        //Annual Component...............x....................x..............................x............................x.............................x................x
        [HttpPost("CreateAnnualComponent")]
        public async Task<IActionResult> CreateAnnualComponent([FromBody] List<AnnualComponentsDto> obj_AnnualComponentsDto)
        {

            if (obj_AnnualComponentsDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _BankMaster_BL.CreateAnnualComponent(obj_AnnualComponentsDto);


            if (!result.IsSuccessfulEmployeeBankDetail)
            {
                return BadRequest(new EmployeeBankDetailResponseDto { Errors = result.Errors });
            }

            return Ok(result);

        }

        [HttpGet("AnnualComponentList")]
        public List<AnnualComponentsResponseDto> AnnualComponentList()
        {
            var result = _BankMaster_BL.AnnualComponentList();

            return result;
        }

        [HttpDelete("DeleteAnnualComponent")]
        public async Task<bool> DeleteAnnualComponent(Guid AnnualComponentsId)
        {
            var AnnualComponentToDelet = await _BankMaster_BL.DeleteAnnualComponent(AnnualComponentsId);


            return AnnualComponentToDelet;

        }


        [HttpGet("GetEmployeesForAnnualComponent")]
        public async Task<IActionResult> GetEmployeesForAnnualComponent()
        {
            var employees = await _BankMaster_BL.GetEmployeesForAnnualComponent();
            if (employees == null)
            {
                return NotFound("No employees found with TDS deduction.");
            }
            return Ok(employees);
        }

        [HttpGet("LastSalaryWithDeductions")]
        public async Task<IActionResult> LastSalaryWithDeductions(Guid employeeId)
        {
            var result = await _BankMaster_BL.LastSalaryWithDeductions(employeeId);

            if (result.salary == null)
                return NotFound($"Salary not found for Employee ID {employeeId}.");

            return Ok(result);
        }


    }
}
