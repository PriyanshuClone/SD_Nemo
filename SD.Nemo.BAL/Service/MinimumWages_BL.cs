using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class MinimumWages_BL : IMinimumWages_BL
    {

        private readonly IMinimumWages_DL _MinimumWages_DL;
        private readonly IMapper _mapper;


        public MinimumWages_BL(IMinimumWages_DL MinimumWages_DL, IMapper mapper)
        {
            _MinimumWages_DL = MinimumWages_DL;
            _mapper = mapper;
        }

        public async Task<MinimumWagesCategoryResponse> CreateMinimumWagesCategory(MinimumWagesCategoryDto obj_MinimumWagesCategoryDto)
        {
            MinimumWagesCategoryResponse minimumWagesCategoryResponse = new MinimumWagesCategoryResponse();
            try
            {
                var minimumWagesCategory = _mapper.Map<MinimumWagesCategory>(obj_MinimumWagesCategoryDto);
                var result = await _MinimumWages_DL.CreateMinimumWagesCategory(minimumWagesCategory);

                if (result != null)
                {
                    minimumWagesCategoryResponse.IsSuccessfulMinimumWagesCategory = true;
                }


            }
            catch (Exception ex)
            {
                minimumWagesCategoryResponse.IsSuccessfulMinimumWagesCategory = false;
                minimumWagesCategoryResponse.Errors = new string[] { ex.Message.ToString() };
            }
            return minimumWagesCategoryResponse;
        }

        public List<MinimumWagesCategoryDto> MinimumWagesCategoryList()
        {
            List<MinimumWagesCategory> MinimumWagesCategoryfromdb = _MinimumWages_DL.MinimumWagesCategoryList();
            List<MinimumWagesCategoryDto> minimumWagesCategoryDtos = _mapper.Map<List<MinimumWagesCategoryDto>>(MinimumWagesCategoryfromdb);
            return minimumWagesCategoryDtos;
        }

        public async Task<MinimumWagesCategoryDto> MinimumWagesCategoryById(Guid guidMinimumWagesCategoryById)
        {
            var minimumWagesCategoryDto = await _MinimumWages_DL.MinimumWagesCategoryById(guidMinimumWagesCategoryById);
            MinimumWagesCategoryDto minimumWagesCategoryDto1 = _mapper.Map<MinimumWagesCategoryDto>(minimumWagesCategoryDto);
            return minimumWagesCategoryDto1;
        }

        public async Task<MinimumWagesCategoryResponse> MinimumWagesCategoryUpdate(MinimumWagesCategoryDto minimumWagesCategoryDto)
        {
            MinimumWagesCategory minimumWagesCategory = _mapper.Map<MinimumWagesCategory>(minimumWagesCategoryDto);

            var result = await _MinimumWages_DL.MinimumWagesCategoryUpdate(minimumWagesCategory);
            MinimumWagesCategoryResponse minimumWagesCategoryResponse = new MinimumWagesCategoryResponse();
            if (result != null)
            {
                minimumWagesCategoryResponse.IsSuccessfulMinimumWagesCategory = true;
            }
            else
            {
                minimumWagesCategoryResponse.Errors = new List<string>();
            }
            return minimumWagesCategoryResponse;
        }

        public async Task<bool> DeleteMinimumWagesCategory(Guid guidMinimumWagesCategoryById)
        {
            var minimumWagesCategoryDto = await _MinimumWages_DL.DeleteMinimumWagesCategory(guidMinimumWagesCategoryById);
            return minimumWagesCategoryDto != null;

        
        }



        ////.................x........................x............................x.................x................x.........................x...........................x.....................x




        public async Task<MinimumWagesResponse> CreateMinimumWages(MinimumWagesDto obj_MinimumWagesDto)
        {
            MinimumWagesResponse minimumWagesResponse = new MinimumWagesResponse();
            try
            {
                var MinimumWages = _mapper.Map<MinimumWages>(obj_MinimumWagesDto);
                var result = await _MinimumWages_DL.CreateMinimumWages(MinimumWages);

                if (result != null)
                {
                    minimumWagesResponse.IsSuccessfulMinimumWages = true;
                }


            }
            catch (Exception ex)
            {
                minimumWagesResponse.IsSuccessfulMinimumWages = false;
                minimumWagesResponse.Errors = new string[] { ex.Message.ToString() };
            }
            return minimumWagesResponse;
        }

        public List<MinimumWagesFieldDto> MinimumWagesList()
        {
            List<MinimumWages> MinimumWagesfromdb = _MinimumWages_DL.MinimumWagesList();
            List<MinimumWagesFieldDto> minimumWagesDtos = _mapper.Map<List<MinimumWagesFieldDto>>(MinimumWagesfromdb);
            return minimumWagesDtos;
        }

        public async Task<MinimumWagesFieldDto> MinimumWagesById(Guid guidMinimumWagesById)
        {
            var MinimumWagesDto = await _MinimumWages_DL.MinimumWagesById(guidMinimumWagesById);
            MinimumWagesFieldDto minimumWagesDto = _mapper.Map<MinimumWagesFieldDto>(MinimumWagesDto);
            return minimumWagesDto;
        }

        public async Task<MinimumWagesResponse> MinimumWagesUpdate(MinimumWagesDto minimumWagesDto)
        {
            MinimumWages minimumWages = _mapper.Map<MinimumWages>(minimumWagesDto);

            var result = await _MinimumWages_DL.MinimumWagesUpdate(minimumWages);
            MinimumWagesResponse minimumWagesResponse = new MinimumWagesResponse();
            if (result != null)
            {
                minimumWagesResponse.IsSuccessfulMinimumWages = true;
            }
            else
            {
                minimumWagesResponse.Errors = new List<string>();
            }
            return minimumWagesResponse;
        }

        public async Task<bool> DeleteMinimumWages(Guid guidMinimumWagesById)
        {
            var minimumWagesDto = await _MinimumWages_DL.DeleteMinimumWages(guidMinimumWagesById);
            return minimumWagesDto != null;


        }



    }
}
