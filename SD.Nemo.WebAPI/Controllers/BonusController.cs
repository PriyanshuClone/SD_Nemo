using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BonusController : ControllerBase
    {
        private readonly IBonus_BL _bonus_BL;
        public BonusController(IBonus_BL Bonus_BL)
        {
            _bonus_BL = Bonus_BL;
        }



        [HttpPost("CreateBonusParameter")]
        public async Task<IActionResult> CreateBonusParameter([FromBody] BonusParameterDto obj_BonusParameterDto)
        {
            if (obj_BonusParameterDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusParameter(obj_BonusParameterDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusParameterList")]
        public List<BonusParameterFieldDto> BonusParameterList()
        {
            return _bonus_BL.BonusParameterList();
        }

        [HttpGet("BonusParameterById")]

        public async Task<ActionResult<BonusParameterFieldDto>> BonusParameterById(Guid guidBonusParameterId)
        {
            var bonus = await _bonus_BL.BonusParameterById(guidBonusParameterId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusParameterUpdate")]
        public async Task<ActionResult> BonusParameterUpdate([FromBody] BonusParameterDto bonusParameterDto)
        {
            if (bonusParameterDto.BonusParameterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusParameterUpdate(bonusParameterDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusParameter")]
        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusParameter(guidBonusParameterId);

            return bonusToDelet;

        }





        //Bonus Parameter......................x..........................x................................x...............................x


        [HttpPost("CreateBonusRuleRate")]
        public async Task<IActionResult> CreateBonusRuleRate([FromBody] BonusRuleRateDto obj_BonusRuleRateDto)
        {
            if (obj_BonusRuleRateDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusRuleRate(obj_BonusRuleRateDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("BonusRuleRateList")]
        public List<BonusRuleRateDto> BonusRuleRateList()
        {
            return _bonus_BL.BonusRuleRateList();
        }

        [HttpGet("BonusRuleRateById")]

        public async Task<ActionResult<BonusRuleRateDto>> BonusRuleRateById(Guid guidBonusRuleRateId)
        {
            var bonus = await _bonus_BL.BonusRuleRateById(guidBonusRuleRateId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusRuleRateUpdate")]
        public async Task<ActionResult> BonusRuleRateUpdate([FromBody] BonusRuleRateDto bonusRuleRateDto)
        {
            if (bonusRuleRateDto.BonusRuleRateId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusRuleRateUpdate(bonusRuleRateDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusRuleRate")]
        public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusRuleRate(guidBonusRuleRateId);

            return bonusToDelet;

        }



        //Employee Eligible For Bonus...........................x.................................x.................................x...................x


        [HttpPost("CreateBonusEmployeeEligibilty")]
        public async Task<IActionResult> CreateBonusEmployeeEligibilty([FromBody] EmployeeEligibiltyDetailDto obj_EmployeeEligibiltyDetailDto)
        {
            if (obj_EmployeeEligibiltyDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _bonus_BL.CreateBonusEmployeeEligibilty(obj_EmployeeEligibiltyDetailDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new BonusRuleResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("GetBonusEmployeeEligibiltyList")]
        public List<EmployeeBonusEligibiltyRequestDto> GetBonusEmployeeEligibiltyList(string startYear, string endYear)
        {
            return _bonus_BL.GetBonusEmployeeEligibiltyList(startYear, endYear);
        }

        [HttpGet("BonusEmployeeEligibiltyList")]
        public List<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyList()
        {
            return _bonus_BL.BonusEmployeeEligibiltyList();
        }

        [HttpGet("BonusEmployeeEligibiltyById")]

        public async Task<ActionResult<EmployeeEligibiltyDetailDto>> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {
            var bonus = await _bonus_BL.BonusEmployeeEligibiltyById(BonusEligibiltyDetailId);
            if (bonus == null)
            {
                return NotFound("invalid Id");
            }
            return (bonus);
        }


        [HttpPut("BonusEmployeeEligibiltyUpdate")]
        public async Task<ActionResult> BonusEmployeeEligibiltyUpdate([FromBody] EmployeeEligibiltyDetailDto employeeEligibiltyDetailDto)
        {
            if (employeeEligibiltyDetailDto.BonusParameterId == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _bonus_BL.BonusEmployeeEligibiltyUpdate(employeeEligibiltyDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteBonusEmployeeEligibilty")]
        public async Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId)
        {
            var bonusToDelet = await _bonus_BL.DeleteBonusEmployeeEligibilty(BonusEligibiltyDetailId);

            return bonusToDelet;

        }






    }
}
