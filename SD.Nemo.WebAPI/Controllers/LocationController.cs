using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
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
        public List<LocationResponseDto> LocationList()
        {
            return _Location_BL.LocationList();
        }


        [HttpGet("LocationListByTypeId")]
        public List<LocationDto> LocationListByTypeId(int LocationTypeId)
        {
            return _Location_BL.LocationListByTypeId(LocationTypeId);
        }

        [HttpGet("LocationListById")]
        public List<LocationDto> LocationListById(Guid LocationId)
        {
            return _Location_BL.LocationListById(LocationId);
        }

        [HttpGet("GetAllCountry")]
        public List<LocationDto> GetAllCountry()
        {
            return _Location_BL.GetAllCountry();
        }



        [HttpGet("GetAllStateOfCountry")]
        public List<LocationDto> GetAllStateOfCountry(Guid ParrentLocationId)
        {
            return _Location_BL.GetAllStateOfCountry(ParrentLocationId);
        }

        [HttpGet("GetAllCityOfCountry")]
        public List<LocationDto> GetAllCityOfCountry(Guid ParrentLocationId)
        {
            return _Location_BL.GetAllCityOfCountry(ParrentLocationId);
        }

        [HttpPut("UpdateLocation")]
        public async Task<IActionResult> UpdateLocation([FromBody] LocationDto obj_LocationDto)
        {
            if (obj_LocationDto == null || obj_LocationDto.Id == Guid.Empty || !ModelState.IsValid)
                return BadRequest();
            
            var result = await _Location_BL.UpdateLocation(obj_LocationDto);

            if (!result.IsSuccessfulLocation)
            {
                return StatusCode(500, new LocationResponse { Errors = result.Errors });
            }

            return StatusCode(200);
        }



    }
}
