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
        private readonly ILogger<CurrencyController> _logger;
        public CurrencyController(ICurrency_BL Currency_BL, ILogger<CurrencyController> logger)
        {
            _Currency_BL = Currency_BL;
            _logger = logger;
        }

        [HttpPost("CreateCurrency")]
        public async Task<IActionResult> CreateCurrency([FromBody] CurrencyDto obj_CurrencyDto)
        {
            _logger.LogInformation(" CreateCurrency in controller start here with Request{CurrencyDto}" , obj_CurrencyDto);
            if (obj_CurrencyDto == null || !ModelState.IsValid)
            {
                _logger.LogError("failed to fetch data{obj_CurrencyDto}", obj_CurrencyDto);
                return BadRequest();

            }

            _logger.LogInformation("_Currency_BL.CreateCurrency start here..");
            var result = await _Currency_BL.CreateCurrency(obj_CurrencyDto);

            if (!result.IsSuccessfulCurrencyResponse)
            {
                return StatusCode(500, new CurrencyResponse { Errors = result.Errors });
            }
            else
            {
                var successResponse = new { Message = "Currency created successfully." };
                _logger.LogInformation("CreateCurrency in controller end here with Status 200. Response: {Response}", successResponse);
                return StatusCode(200, successResponse);
            }
        }

        [HttpGet("CurrencyList")]
        public List<CurrencyDto> CurrencyList()
        {
            _logger.LogInformation("CurrencyList in controller start here..");

            _logger.LogInformation("_Currency_BL.CurrencyList start here ....");
            var result = _Currency_BL.CurrencyList();

        _logger.LogInformation(" CurrencyList in controller end here : {result}", result);
            return result;
        }

        [HttpGet("CurrencyById")]

        public async Task<ActionResult<CurrencyDto>> CurrencyById(Guid guidCurrencyId)
        {
            _logger.LogInformation("CurrencyById in controller with Request{guidCurrencyId}", guidCurrencyId);

            _logger.LogInformation(" _Currency_BL.CurrencyById start here..");
            var CurrencyDto = await _Currency_BL.CurrencyById(guidCurrencyId);
            if (CurrencyDto == null)
            {
                _logger.LogError("failed to fetch data ");
                return NotFound("invalid Id");
            }

            _logger.LogInformation("CurrencyById in controller with Response{CurrencyDto}", CurrencyDto);
            return (CurrencyDto);
        }


        [HttpPut("CurrencyUpdate")]
        public async Task<ActionResult> CurrencyUpdate([FromBody] CurrencyDto currencyDto)
        {
            _logger.LogInformation("CurrencyUpdate in Controller with  Request { CurrencyUpdate}", currencyDto);
            if (currencyDto.Id == null || !ModelState.IsValid)
            {
                _logger.LogError("failed to fetch data");
                return BadRequest();
            }
            _logger.LogInformation(" _Currency_BL.CurrencyUpdate start here..");
            await _Currency_BL.CurrencyUpdate(currencyDto);


            _logger.LogInformation("successfully retreive data from CurrencyUpdate in controller ");
            return NoContent();
        }


        [HttpDelete("DeleteCurrency")]
        public async Task<bool> DeleteCurrency(Guid guidCurrencyId)
        {
            _logger.LogInformation("DeleteCurrency in controller with Request {guidCurrencyId}", guidCurrencyId);

            _logger.LogInformation(" _Currency_BL.DeleteCurrency start here..");
            var CurrencyDtoToDelet = await _Currency_BL.DeleteCurrency(guidCurrencyId);

            _logger.LogInformation(" DeleteCurrency in controller with Response {CurrencyDtoToDelet}", CurrencyDtoToDelet);
            return CurrencyDtoToDelet;

        }




    }
}
