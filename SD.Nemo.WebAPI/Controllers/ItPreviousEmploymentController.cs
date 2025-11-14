using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ItPreviousEmploymentController : ControllerBase
    {

        private readonly IItPreviousEmployment_BL _ItPreviousEmployment_BL;
        public ItPreviousEmploymentController(IItPreviousEmployment_BL ItPreviousEmployment_BL)
        {
            _ItPreviousEmployment_BL = ItPreviousEmployment_BL;
        }

        [HttpPost("CreateItPreviousEmployment_BL")]
        public async Task<IActionResult> CreateItPreviousEmployment([FromBody] ItPreviousEmploymentDto obj_ItPreviousEmploymentDto)
        {
            if (obj_ItPreviousEmploymentDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _ItPreviousEmployment_BL.CreateItPreviousEmployment(obj_ItPreviousEmploymentDto);


            if (!result.IsSuccessfulItPreviousEmployment)
            {

                return BadRequest(new ItPreviousEmploymentResponse { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ItPreviousEmploymentList")]
        public List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentList()
        {
            return _ItPreviousEmployment_BL.ItPreviousEmploymentList();
        }


        [HttpGet("ItPreviousEmploymentListByEmployeeId")]
        public List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentListByEmployeeId(Guid EmployeeId)
        {
            return _ItPreviousEmployment_BL.ItPreviousEmploymentListByEmployeeId(EmployeeId);
        }


        [HttpGet("ItPreviousEmploymentById")]

        public async Task<ActionResult<ItPreviousEmploymentFieldResponse>> ItPreviousEmploymentById(Guid guidItPreviousEmployment)
        {
            var itPreviousEmploymentFieldResponse = await _ItPreviousEmployment_BL.ItPreviousEmploymentById(guidItPreviousEmployment);
            if (itPreviousEmploymentFieldResponse == null)
            {
                return NotFound("invalid Id");
            }
            return (itPreviousEmploymentFieldResponse);
        }


        [HttpPut("ItPreviousEmploymentUpdate")]
        public async Task<ActionResult> ItPreviousEmploymentUpdate([FromBody] ItPreviousEmploymentDto itPreviousEmploymentDto)
        {
            if (itPreviousEmploymentDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _ItPreviousEmployment_BL.ItPreviousEmploymentUpdate(itPreviousEmploymentDto);
            return NoContent();
        }


        [HttpDelete("DeleteItPreviousEmployment")]
        public async Task<bool> DeleteItPreviousEmployment(Guid guidItPreviousEmployment)
        {
            var ItPreviousEmploymentToDelet = await _ItPreviousEmployment_BL.DeleteItPreviousEmployment(guidItPreviousEmployment);

            return ItPreviousEmploymentToDelet;

        }
    }
}
