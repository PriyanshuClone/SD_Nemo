using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using AutoMapper;
using SD.Nemo.BAL;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {

        private readonly ICurrency_BL _Currency_BL;
        public CurrencyController(ICurrency_BL Currency_BL)
        {
            _Currency_BL = Currency_BL;
        }

        [HttpPost("CreateCurrency")]
        public async Task<IActionResult> CreateCurrency([FromBody] CurrencyDto obj_CurrencyDto)
        {
            if (obj_CurrencyDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Currency_BL.CreateCurrency(obj_CurrencyDto);


            if (!result.IsSuccessfulCurrencyResponse)
            {
                return StatusCode(500, new CurrencyResponse { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("CurrencyList")]
        public List<CurrencyDto> CurrencyList()
        {
            return _Currency_BL.CurrencyList();
        }

        [HttpGet("CurrencyById")]

        public async Task<ActionResult<CurrencyDto>> CurrencyById(Guid guidCurrencyId)
        {
            var CurrencyDto = await _Currency_BL.CurrencyById(guidCurrencyId);
            if (CurrencyDto == null)
            {
                return NotFound("invalid Id");
            }
            return (CurrencyDto);
        }


        [HttpPut("CurrencyUpdate")]
        public async Task<ActionResult> CurrencyUpdate([FromBody] CurrencyDto currencyDto)
        {
            if (currencyDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Currency_BL.CurrencyUpdate(currencyDto);
            return NoContent();
        }


        [HttpDelete("DeleteCurrency")]
        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            var CurrencyDtoToDelet = await _Currency_BL.DeleteCurrency(guidCurrencyId);

            return CurrencyDtoToDelet;

        }




    }
}
