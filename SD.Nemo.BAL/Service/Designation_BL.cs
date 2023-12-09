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
    public class Designation_BL : IDesignation_BL
    {

        private readonly IDesignation_DL _Designation_DL;
        private readonly IMapper _mapper;


        public Designation_BL(IDesignation_DL designation_DL, IMapper mapper)
        {
            _Designation_DL = designation_DL;
            _mapper = mapper;
        }

        public async Task<DesignationResponseDto> CreateDesignation(DesignationDto obj_DesignationDto)
        {
            var designation = _mapper.Map<Designation>(obj_DesignationDto);
            var result = await _Designation_DL.CreateDesignation(designation);
            DesignationResponseDto designationResponseDto = new DesignationResponseDto();
            if (result != null)
            {
                designationResponseDto.IsSuccessfulDesignation = true;
            }
            else
            {
                designationResponseDto.Errors = new List<string>();
            }
            return designationResponseDto;

        }

        public List<DesignationDto> DesignationList()
        {
            List<Designation> Designationfromdb = _Designation_DL.DesignationList();
            List<DesignationDto> designationDto = _mapper.Map<List<DesignationDto>>(Designationfromdb);
            return designationDto;
        }

        public async Task<DesignationDto> DesignationById(Guid guidDesignationId)
        {
            var Designationrequest = await _Designation_DL.DesignationById(guidDesignationId);
            DesignationDto designationDto = _mapper.Map<DesignationDto>(Designationrequest);
            return designationDto;
        }

        public async Task<DesignationResponseDto> DesignationUpdate(DesignationDto designationDto)
        {

            Designation designation = _mapper.Map<Designation>(designationDto);

            var result = await _Designation_DL.DesignationUpdate(designation);
            DesignationResponseDto designationResponseDto = new DesignationResponseDto();
            if (result != null)
            {
                designationResponseDto.IsSuccessfulDesignation = true;
            }
            else
            {
                designationResponseDto.Errors = new List<string>();
            }
            return designationResponseDto;
        }

        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            var DesignationToDelet = await _Designation_DL.DeleteDesignation(guidDesignationId);
            return DesignationToDelet != null;

        }
    }
}
