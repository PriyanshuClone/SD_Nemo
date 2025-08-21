using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftManagmentController : ControllerBase
    {
        private readonly IShift_BL _shift_BL;
        public ShiftManagmentController(IShift_BL shift_BL)
        {
            _shift_BL = shift_BL;
        }

        [HttpPost("CreateShift")]
        public async Task<IActionResult> CreateShift([FromBody] ShiftDto obj_ShiftDto)
        {
            if (obj_ShiftDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _shift_BL.CreateShift(obj_ShiftDto);


            if (!result.IsSuccessfulBonusRule)
            {

                return BadRequest(new ShiftResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("ShiftList")]
        public List<ShiftDto> ShiftList()
        {
            return _shift_BL.ShiftList();
        }

        [HttpGet("ShiftById")]

        public async Task<ActionResult<ShiftDto>> ShiftById(Guid ShiftID)
        {
            var Shift = await _shift_BL.ShiftById(ShiftID);
            if (Shift == null)
            {
                return NotFound("invalid Id");
            }
            return (Shift);
        }





        [HttpPut("ShiftUpdate")]
        public async Task<ActionResult> ShiftUpdate([FromBody] ShiftDto shiftDto)
        {
            if (shiftDto.ShiftID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _shift_BL.ShiftUpdate(shiftDto);
            return NoContent();
        }


        [HttpDelete("DeleteShift")]
        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var ShiftToDelet = await _shift_BL.DeleteShift(ShiftID);

            return ShiftToDelet;

        }
    }
}
