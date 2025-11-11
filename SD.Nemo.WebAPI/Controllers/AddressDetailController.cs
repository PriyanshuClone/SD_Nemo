using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddressDetailController : ControllerBase
    {

        private readonly IAddressDetail_BL _AddressDetail_BL;
        public AddressDetailController(IAddressDetail_BL AddressDetail_BL)
        {
            _AddressDetail_BL = AddressDetail_BL;
        }

        [HttpPost("CreateAddressDetail")]
        public async Task<IActionResult> CreateAddressDetail([FromBody] AddressDetailRequestDto obj_AddressDetailRequestDto)
        {
            if (obj_AddressDetailRequestDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _AddressDetail_BL.CreateAddressDetail(obj_AddressDetailRequestDto);


            if (!result.IsSuccessfulAddressDetail)
            {

                return BadRequest(new AddressDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("AddressDetailList")]
        public List<AddressDetaillFieldResponseDto> AddressDetailList(Guid guidEmployeeId)
        {
            return _AddressDetail_BL.AddressDetailList(guidEmployeeId);
        }

        [HttpGet("AddressDetailById")]

        public async Task<ActionResult<AddressDetaillFieldResponseDto>> AddressDetailById(Guid guidAddressId)
        {
            var addressDetailRequestDto = await _AddressDetail_BL.AddressDetailById(guidAddressId);
            if (addressDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (addressDetailRequestDto);
        }


        [HttpPut("AddressDetailUpdate")]
        public async Task<ActionResult> AddressDetailUpdate([FromBody] AddressDetailRequestDto addressDetailRequestDto)
        {
            if (addressDetailRequestDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _AddressDetail_BL.AddressDetailUpdate(addressDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteAddressDetail")]
        public async Task<bool> DeleteAddressDetail(Guid guidAddressId)
        {
            var AddressToDelet = await _AddressDetail_BL.DeleteAddressDetail(guidAddressId);

            return AddressToDelet;

        }

    }
}
