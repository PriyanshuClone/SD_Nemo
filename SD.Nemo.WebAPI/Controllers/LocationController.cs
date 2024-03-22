using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {

        private readonly ILocation_BL _Location_BL;
        public LocationController(ILocation_BL Location_BL)
        {
            _Location_BL = Location_BL;
        }

        [HttpPost("CreateLocation")]
        public async Task<IActionResult> CreateLocation([FromBody] LocationDto obj_LocationDto)
        {
            if (obj_LocationDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _Location_BL.CreateLocation(obj_LocationDto);


            if (!result.IsSuccessfulLocation)
            {
                return StatusCode(500, new LocationResponse { Errors = result.Errors });
                // return BadRequest(new CompanyResponseDto { Errors = result.Errors });
            }
            else
            {
                return StatusCode(200);
            }



        }

        [HttpGet("LocationList")]
        public List<LocationDto> LocationList()
        {
            return _Location_BL.LocationList();
        }


        [HttpGet("LocationByList")]
        public List<LocationDto> LocationByList(Guid LocationTypeId)
        {
            return _Location_BL.LocationByList(LocationTypeId);
        }




    }
}
