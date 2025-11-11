using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ItInvestmentController : ControllerBase
    {

        private readonly IItInvestment_BL _ItInvestment_BL;
        public ItInvestmentController(IItInvestment_BL ItInvestment_BL)
        {
            _ItInvestment_BL = ItInvestment_BL;
        }

        [HttpPost("CreateItInvestmentSection")]
        public async Task<IActionResult> CreateItInvestmentSection([FromBody] ItInvestmentSectionDto obj_ItInvestmentSectionDto)
        {
            if (obj_ItInvestmentSectionDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItInvestment_BL.CreateItInvestmentSection(obj_ItInvestmentSectionDto);


            if (!result.IsSuccessfulItInvestmentSection)
            {

                return BadRequest(new ItInvestmentSectionResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItInvestmentSectionList")]
        public List<ItInvestmentSectionDto> ItInvestmentSectionList()
        {
            return _ItInvestment_BL.ItInvestmentSectionList();
        }

        [HttpGet("ItInvestmentSectionById")]

        public async Task<ActionResult<ItInvestmentSectionDto>> ItInvestmentSectionById(Guid ItInvestmentSectionId)
        {
            var itInvestmentSectionDto = await _ItInvestment_BL.ItInvestmentSectionById(ItInvestmentSectionId);
            if (itInvestmentSectionDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itInvestmentSectionDto);
        }


        [HttpPut("ItInvestmentSectionUpdate")]
        public async Task<ActionResult> ItInvestmentSectionUpdate([FromBody] ItInvestmentSectionDto itInvestmentSectionDto)
        {
            if (itInvestmentSectionDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItInvestment_BL.ItInvestmentSectionUpdate(itInvestmentSectionDto);
            return NoContent();
        }


        [HttpDelete("DeleteitInvestmentSection")]
        public async Task<bool> DeleteitInvestmentSection(Guid ItInvestmentSectionId)
        {
            var ItInvestmentSectionToDelet = await _ItInvestment_BL.DeleteitInvestmentSection(ItInvestmentSectionId);

            return ItInvestmentSectionToDelet;

        }


        ////ItInvestmentOption...........x....................x...................x.....................x.....x



        [HttpPost("CreateItInvestmentOption")]
        public async Task<IActionResult> CreateItInvestmentOption([FromBody] ItInvestmentOptionDto obj_ItInvestmentOptionDto)
        {
            if (obj_ItInvestmentOptionDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItInvestment_BL.CreateItInvestmentOption(obj_ItInvestmentOptionDto);


            if (!result.IsSuccessfulItInvestmentOption)
            {

                return BadRequest(new ItInvestmentOptionResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItInvestmentOptionList")]
        public List<ItInvestmentOptionDto> ItInvestmentOptionList()
        {
            return _ItInvestment_BL.ItInvestmentOptionList();
        }

        [HttpGet("ItInvestmentOptionById")]

        public async Task<ActionResult<ItInvestmentOptionDto>> ItInvestmentOptionById(Guid ItInvestmentOptionId)
        {
            var itInvestmentOptionDto = await _ItInvestment_BL.ItInvestmentOptionById(ItInvestmentOptionId);
            if (itInvestmentOptionDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itInvestmentOptionDto);
        }


        [HttpPut("ItInvestmentOptionUpdate")]
        public async Task<ActionResult> ItInvestmentOptionUpdate([FromBody] ItInvestmentOptionDto itInvestmentOptionDto)
        {
            if (itInvestmentOptionDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItInvestment_BL.ItInvestmentOptionUpdate(itInvestmentOptionDto);
            return NoContent();
        }


        [HttpDelete("DeleteitInvestmentOption")]
        public async Task<bool> DeleteitInvestmentOption(Guid ItInvestmentOptionId)
        {
            var DeleteitInvestmentOptionToDelet = await _ItInvestment_BL.DeleteitInvestmentOption(ItInvestmentOptionId);

            return DeleteitInvestmentOptionToDelet;

        }



        ////ItInvestmentAmountDto............x...................x..........x...............x...............x...x



        [HttpPost("CreateItInvestmentAmount")]
        public async Task<IActionResult> CreateItInvestmentAmount([FromBody] ItInvestmentAmountDto obj_ItInvestmentAmountDto)
        {
            if (obj_ItInvestmentAmountDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItInvestment_BL.CreateItInvestmentAmount(obj_ItInvestmentAmountDto);


            if (!result.IsSuccessfulItInvestmentAmount )
            {

                return BadRequest(new ItInvestmentAmountResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItInvestmentAmountList")]
        public List<ItInvestmentAmountDto> ItInvestmentAmountList()
        {
            return _ItInvestment_BL.ItInvestmentAmountList();
        }

        [HttpGet("ItInvestmentAmountById")]

        public async Task<ActionResult<ItInvestmentAmountDto>> ItInvestmentAmountById(Guid ItInvestmentAmountId)
        {
            var itInvestmentAmountDto = await _ItInvestment_BL.ItInvestmentAmountById(ItInvestmentAmountId);
            if (itInvestmentAmountDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itInvestmentAmountDto);
        }


        [HttpPut("ItInvestmentAmountUpdate")]
        public async Task<ActionResult> ItInvestmentAmountUpdate([FromBody] ItInvestmentAmountDto itInvestmentAmountDto)
        {
            if (itInvestmentAmountDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItInvestment_BL.ItInvestmentAmountUpdate(itInvestmentAmountDto);
            return NoContent();
        }


        [HttpDelete("DeleteitInvestmentAmount")]
        public async Task<bool> DeleteitInvestmentAmount(Guid ItInvestmentAmountId)
        {
            var DeleteitInvestmentAmountToDelet = await _ItInvestment_BL.DeleteitInvestmentAmount(ItInvestmentAmountId);

            return DeleteitInvestmentAmountToDelet;

        }


        ////ItOtherSourcesOfIncomeHead.............x...............x...............x................x.............x



        [HttpPost("CreateItOtherSourcesOfIncomeHead")]
        public async Task<IActionResult> CreateItOtherSourcesOfIncomeHead([FromBody] ItOtherSourcesOfIncomeHeadDto obj_ItOtherSourcesOfIncomeHeadDto)
        {
            if (obj_ItOtherSourcesOfIncomeHeadDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItInvestment_BL.CreateItOtherSourcesOfIncomeHead(obj_ItOtherSourcesOfIncomeHeadDto);


            if (!result.IsSuccessfulItOtherSourcesOfIncomeHead)
            {

                return BadRequest(new ItOtherSourcesOfIncomeHeadResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItOtherSourcesOfIncomeHeadList")]
        public List<ItOtherSourcesOfIncomeHeadDto> ItOtherSourcesOfIncomeHeadList()
        {
            return _ItInvestment_BL.ItOtherSourcesOfIncomeHeadList();
        }

        [HttpGet("ItOtherSourcesOfIncomeHeadById")]

        public async Task<ActionResult<ItOtherSourcesOfIncomeHeadDto>> ItOtherSourcesOfIncomeHeadById(Guid ItOtherSourcesOfIncomeHeadId)
        {
            var itOtherSourcesOfIncomeHeadDto = await _ItInvestment_BL.ItOtherSourcesOfIncomeHeadById(ItOtherSourcesOfIncomeHeadId);
            if (itOtherSourcesOfIncomeHeadDto == null)
            {
                return NotFound("invalid Id");
            }
            return (itOtherSourcesOfIncomeHeadDto);
        }


        [HttpPut("ItOtherSourcesOfIncomeHeadUpdate")]
        public async Task<ActionResult> ItOtherSourcesOfIncomeHeadUpdate([FromBody] ItOtherSourcesOfIncomeHeadDto otherSourcesOfIncomeHeadDto)
        {
            if (otherSourcesOfIncomeHeadDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItInvestment_BL.ItOtherSourcesOfIncomeHeadUpdate(otherSourcesOfIncomeHeadDto);
            return NoContent();
        }


        [HttpDelete("DeleteItOtherSourcesOfIncomeHead")]
        public async Task<bool> DeleteItOtherSourcesOfIncomeHead(Guid ItOtherSourcesOfIncomeHeadId)
        {
            var DeleteItOtherSourcesOfIncomeHeadToDelet = await _ItInvestment_BL.DeleteItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHeadId);

            return DeleteItOtherSourcesOfIncomeHeadToDelet;

        }



        ////ItOtherSourcesOfIncomeAmountDto......x..............x................x............x.................x.....x




        [HttpPost("CreateItOtherSourcesOfIncomeAmount")]
        public async Task<IActionResult> CreateItOtherSourcesOfIncomeAmount([FromBody] ItOtherSourcesOfIncomeAmountDto obj_ItOtherSourcesOfIncomeAmountDto)
        {
            if (obj_ItOtherSourcesOfIncomeAmountDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItInvestment_BL.CreateItOtherSourcesOfIncomeAmount(obj_ItOtherSourcesOfIncomeAmountDto);


            if (!result.IsSuccessfulItOtherSourcesOfIncomeAmount)
            {

                return BadRequest(new ItOtherSourcesOfIncomeAmountResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItOtherSourcesOfIncomeAmountList")]
        public List<ItOtherSourcesOfIncomeAmountDto> ItOtherSourcesOfIncomeAmountList()
        {
            return _ItInvestment_BL.ItOtherSourcesOfIncomeAmountList();
        }

        [HttpGet("ItOtherSourcesOfIncomeAmountById")]

        public async Task<ActionResult<ItOtherSourcesOfIncomeAmountDto>> ItOtherSourcesOfIncomeAmountById(Guid ItOtherSourcesOfIncomeAmountId)
        {
            var itOtherSourcesOfIncomeAmount = await _ItInvestment_BL.ItOtherSourcesOfIncomeAmountById(ItOtherSourcesOfIncomeAmountId);
            if (itOtherSourcesOfIncomeAmount == null)
            {
                return NotFound("invalid Id");
            }
            return (itOtherSourcesOfIncomeAmount);
        }


        [HttpPut("ItOtherSourcesOfIncomeAmountUpdate")]
        public async Task<ActionResult> ItOtherSourcesOfIncomeAmountUpdate([FromBody] ItOtherSourcesOfIncomeAmountDto otherSourcesOfIncomeAmountDto)
        {
            if (otherSourcesOfIncomeAmountDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItInvestment_BL.ItOtherSourcesOfIncomeAmountUpdate(otherSourcesOfIncomeAmountDto);
            return NoContent();
        }


        [HttpDelete("DeleteItOtherSourcesOfIncomeAmount")]
        public async Task<bool> DeleteItOtherSourcesOfIncomeAmount(Guid ItOtherSourcesOfIncomeAmountId)
        {
            var DeleteItOtherSourcesOfIncomeAmountToDelet = await _ItInvestment_BL.DeleteItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmountId);

            return DeleteItOtherSourcesOfIncomeAmountToDelet;

        }


    }
}
