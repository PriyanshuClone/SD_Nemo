using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class LocationType_BL : ILocationType_BL
    {

        private readonly ILocationType_DL _LocationType_DL;
        private readonly IMapper _mapper;


        public LocationType_BL(ILocationType_DL LocationType_DL, IMapper mapper)
        {
            _LocationType_DL = LocationType_DL;
            _mapper = mapper;
        }

        public async Task<LocationTypeResponse> CreateLocationType(LocationTypeDto obj_LocationTypeDto)
        {
            LocationTypeResponse locationTypeResponse = new LocationTypeResponse();
            try
            {
                var locationType = _mapper.Map<LocationType>(obj_LocationTypeDto);
                var result = await _LocationType_DL.CreateLocationType(locationType);

                if (result != null)
                {
                    locationTypeResponse.IsSuccessfulLocationType = true;
                }


            }
            catch (Exception ex)
            {
                locationTypeResponse.IsSuccessfulLocationType = false;
                locationTypeResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return locationTypeResponse;
        }

        public List<LocationTypeDto> LocationTypeList()
        {
            List<LocationType> LocationTypefromdb = _LocationType_DL.LocationTypeList();
            List<LocationTypeDto> locationTypeDtos = _mapper.Map<List<LocationTypeDto>>(LocationTypefromdb);
            return locationTypeDtos;
        }

        public async Task<LocationTypeDto> LocationTypeById(Guid guidLocationTypeId)
        {
            var locationTypeDto = await _LocationType_DL.LocationTypeById(guidLocationTypeId);
            LocationTypeDto locationTypeDto1 = _mapper.Map<LocationTypeDto>(locationTypeDto);
            return locationTypeDto1;
        }

        public async Task<LocationTypeResponse> LocationTypeUpdate(LocationTypeDto locationTypeDto)
        {
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            LocationType locationType = _mapper.Map<LocationType>(locationTypeDto);

            var result = await _LocationType_DL.LocationTypeUpdate(locationType);
            LocationTypeResponse locationTypeResponse = new LocationTypeResponse();
            if (result != null)
            {
                locationTypeResponse.IsSuccessfulLocationType = true;
            }
            else
            {
                locationTypeResponse.Errors = new List<string>();
            }
            return locationTypeResponse;
        }

        public async Task<bool> DeleteLocationType(Guid guidLocationTypeId)
        {
            var LocationTypeDtoToDelet = await _LocationType_DL.DeleteLocationType(guidLocationTypeId);
            return LocationTypeDtoToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }

    }
}
