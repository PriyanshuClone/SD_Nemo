using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxSandBoxController : ControllerBase
    {
        private readonly ITaxSandBox_BL _taxSandBox_BL;
        private readonly SandBoxApiService _SandBoxApiService;

        public TaxSandBoxController(ITaxSandBox_BL taxSandBox_BL , SandBoxApiService tdsApiService)
        {
            _taxSandBox_BL = taxSandBox_BL;
            _SandBoxApiService = tdsApiService;
        }

        

        [HttpPost("PanVerify")]
        public async Task<IActionResult> PanVerify(Guid branchId, string schemaName, [FromBody] PanVerifyRequestDto request)
        {
            var result = await _taxSandBox_BL.PanVerifyAsync(request, branchId, schemaName);
            return Ok(result);
        }
    }
}
