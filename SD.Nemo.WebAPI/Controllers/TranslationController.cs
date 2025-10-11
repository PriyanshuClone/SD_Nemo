using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService_BL _BL;
        public TranslationController(ITranslationService_BL BL)
        {
            _BL = BL;
        }


        [AllowAnonymous]
        [HttpGet("languageCode")]
        public async Task<IActionResult> GetTranslations(string languageCode)
        {
            var data = await _BL.GetTranslationsAsync(languageCode);
            return Ok(data);
        }

        [AllowAnonymous]
        [HttpGet("duallanguage")]
        public async Task<IActionResult> GetDual(string primary, string secondary)
        {
            var data = await _BL.GetDualTranslationsAsync(primary, secondary);
            return Ok(data);
        }

        [AllowAnonymous]
        [HttpPost("CreateTranslate")]
       public async Task<IActionResult> Create([FromBody] Translation translation)
        {
            var data = await _BL.CreateTranslationAsync(translation);
            return Ok(data);
        }


        [AllowAnonymous]
        [HttpPut("UpdateTranslate")]
        public async Task<IActionResult> Update(Guid TranslationId, [FromBody] string text)
        {
            var data = await _BL.UpdateTranslationAsync(TranslationId, text);
            return Ok(data);
        }

        [AllowAnonymous]
        [HttpDelete("Deletetranslate")]
        public async Task<IActionResult> Delete(Guid TranslationId)
        {
            var data = await _BL.DeleteTranslationAsync(TranslationId);
            return Ok(data);    
        }


        [AllowAnonymous]
        [HttpGet("GeneratePayslip")]
        public async Task<IActionResult> GeneratePayslipGet(
       [FromQuery] Guid employeeId,
       [FromQuery] int month,
       [FromQuery] int year,
       [FromQuery] string primaryLang,
       [FromQuery] string? secondaryLang = null)
        {
            try
            {
                var pdfBytes = await _BL.GeneratePayslipAsync(employeeId, month, year, primaryLang, secondaryLang);
                return File(pdfBytes, "application/pdf", $"Payslip_{employeeId}_{month}_{year}.pdf");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error generating payslip", details = ex.Message });
            }
        }

        public class PayslipRequest
        {
            public Guid EmployeeId { get; set; }
            public int Month { get; set; }
            public int Year { get; set; }
            public string PrimaryLang { get; set; } = "en";
            public string? SecondaryLang { get; set; }
        }


        [AllowAnonymous]
        [HttpPost("GeneratePayslip")]
        public async Task<IActionResult> GeneratePayslipPost([FromBody] PayslipRequest request)
        {
            try
            {
                var pdfBytes = await _BL.GeneratePayslipAsync(
                    request.EmployeeId,
                    request.Month,
                    request.Year,
                    request.PrimaryLang,
                    request.SecondaryLang
                );

                return File(pdfBytes, "application/pdf", $"Payslip_{request.EmployeeId}_{request.Month}_{request.Year}.pdf");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error generating payslip", details = ex.Message });
            }
        }


    }
}
