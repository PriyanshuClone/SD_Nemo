using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Location_BL: ILocation_BL
    {

        private readonly ILocation_DL _Location_DL;
        private readonly IMapper _mapper;


        public Location_BL(ILocation_DL Location_DL, IMapper mapper)
        {
            _Location_DL = Location_DL;
            _mapper = mapper;
        }

        public async Task<LocationResponse> CreateLocation(LocationDto obj_LocationDto)
        {
            LocationResponse locationResponse = new LocationResponse();
            try
            {
                var location = _mapper.Map<Location>(obj_LocationDto);
                var result = await _Location_DL.CreateLocation(location);

                if (result != null)
                {
                    locationResponse.IsSuccessfulLocation = true;
                }


            }
            catch (Exception ex)
            {
                locationResponse.IsSuccessfulLocation = false;
                locationResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return locationResponse;
        }

        public List<LocationResponseDto> LocationList()
        {
            List<Location> Locationfromdb = _Location_DL.LocationList();
            List<LocationResponseDto> locationDtos = _mapper.Map<List<LocationResponseDto>>(Locationfromdb);
            return locationDtos;
        }


        public List<LocationDto> LocationListByTypeId(int LocationTypeId)
        {
            List<Location> LocationFromdb = _Location_DL.LocationListByTypeId(LocationTypeId);
            List<LocationDto> locationDtos = _mapper.Map<List<LocationDto>>(LocationFromdb);
            return locationDtos;
        }

        public List<LocationDto> LocationListById(Guid LocationId)
        {
            List<Location> LocationFromdb = _Location_DL.LocationListById(LocationId);
            List<LocationDto> locationDtos = _mapper.Map<List<LocationDto>>(LocationFromdb);
            return locationDtos;
        }

        public List<LocationDto> GetAllCountry()
        {
            List<Location> LocationFromdb = _Location_DL.GetAllCountry();
            List<LocationDto> locationDtos = _mapper.Map<List<LocationDto>>(LocationFromdb);
            return locationDtos;
        }


        public List<LocationDto> GetAllStateOfCountry(Guid ParrentLocationId)
        {
            List<Location> LocationFromdb = _Location_DL.GetAllStateOfCountry(ParrentLocationId);
            List<LocationDto> locationDtos = _mapper.Map<List<LocationDto>>(LocationFromdb);
            return locationDtos;
        }


        public List<LocationDto> GetAllCityOfCountry(Guid ParrentLocationId)
        {
            List<Location> LocationFromdb = _Location_DL.GetAllCityOfCountry(ParrentLocationId);
            List<LocationDto> locationDtos = _mapper.Map<List<LocationDto>>(LocationFromdb);
            return locationDtos;
        }

        public async Task<LocationResponse> UpdateLocation(LocationDto obj_LocationDto)
        {
            LocationResponse locationResponse = new LocationResponse();
            try
            {
                var location = _mapper.Map<Location>(obj_LocationDto);
                var result = await _Location_DL.UpdateLocation(location);

                if (result != null)
                {
                    locationResponse.IsSuccessfulLocation = true;
                }
            }
            catch (Exception ex)
            {
                locationResponse.IsSuccessfulLocation = false;
                locationResponse.Errors = new string[] { ex.Message.ToString() };
            }
            return locationResponse;
        }





    }
}
