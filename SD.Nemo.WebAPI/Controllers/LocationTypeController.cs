using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LocationTypeController : ControllerBase
    {



        private readonly ILocationType_BL _LocationType_BL;
        public LocationTypeController(ILocationType_BL LocationType_BL)
        {
            _LocationType_BL = LocationType_BL;
        }

        [HttpPost("CreateLocationType")]
        public async Task<IActionResult> CreateLocationType([FromBody] LocationTypeDto obj_LocationTypeDto)
        {
            if (obj_LocationTypeDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _LocationType_BL.CreateLocationType(obj_LocationTypeDto);


            if (!result.IsSuccessfulLocationType)
            {
                return StatusCode(500, new LocationTypeResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("LocationTypeList")]
        public List<LocationTypeDto> LocationTypeList()
        {
            return _LocationType_BL.LocationTypeList();
        }

        [HttpGet("LocationTypeById")]

        public async Task<ActionResult<LocationTypeDto>> LocationTypeById(Guid guidLocationTypeId)
        {
            var locationTypeDto = await _LocationType_BL.LocationTypeById(guidLocationTypeId);
            if (locationTypeDto == null)
            {
                return NotFound("invalid Id");
            }
            return (locationTypeDto);
        }


        [HttpPut("LocationTypeUpdate")]
        public async Task<ActionResult> LocationTypeUpdate([FromBody] LocationTypeDto locationTypeDto)
        {
            if (locationTypeDto.Id == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _LocationType_BL.LocationTypeUpdate(locationTypeDto);
            return NoContent();
        }


        [HttpDelete("DeleteLocationType")]
        public async Task<bool> DeleteLocationType(int guidLocationTypeId)
        {
            var LocationTypeToDelet = await _LocationType_BL.DeleteLocationType(guidLocationTypeId);

            return LocationTypeToDelet;

        }
    }
}
