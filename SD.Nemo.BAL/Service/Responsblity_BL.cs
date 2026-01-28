using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Responsblity_BL : IResponsblity_BL
    {
        private readonly IResponsblity_DL _Responsblity_DL;
        private readonly IMapper _mapper;


        public Responsblity_BL(IResponsblity_DL Responsblity_DL, IMapper mapper)
        {
            _Responsblity_DL = Responsblity_DL;
            _mapper = mapper;
        }

        public async Task<ResponsiblityResponseDto> CreateResponsblity(ResponsiblityMasterDto obj_ResponsiblityMasterDto)
        {
            var objResponsiblityMasterDto = _mapper.Map<ResponsiblityMaster>(obj_ResponsiblityMasterDto);
            var result = await _Responsblity_DL.CreateResponsblity(objResponsiblityMasterDto);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;

        }

        public List<ResponsiblityMasterDto> ResponsblityList()
        {
            List<ResponsiblityMaster> ResponsiblityMasterfromdb = _Responsblity_DL.ResponsblityList();
            List<ResponsiblityMasterDto> responsiblityMasterDtos = _mapper.Map<List<ResponsiblityMasterDto>>(ResponsiblityMasterfromdb);
            return responsiblityMasterDtos;
        }

        public async Task<ResponsiblityMasterDto> ResponsblityById(Guid ResponsiblityMasterID)
        {
            var ResponsblityByIdDto = await _Responsblity_DL.ResponsblityById(ResponsiblityMasterID);
            ResponsiblityMasterDto bonusParameterDto = _mapper.Map<ResponsiblityMasterDto>(ResponsblityByIdDto);
            return bonusParameterDto;
        }

        public async Task<ResponsiblityResponseDto> ResponsblityUpdate(ResponsiblityMasterDto ResponsblityByIdDto)
        {
            ResponsiblityMaster responsiblityMaster = _mapper.Map<ResponsiblityMaster>(ResponsblityByIdDto);

            var result = await _Responsblity_DL.ResponsblityUpdate(responsiblityMaster);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;
        }

        public async Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID)
        {
            var BonusToDelet = await _Responsblity_DL.DeleteResponsblity(ResponsiblityMasterID);
            return BonusToDelet != null;
        }

        //........................................x.................................................x..........................................x.........................................x
        public async Task<ResponsiblityResponseDto> CreateResponsiblityArchMapping(ResponsiblityArchMappingDto obj_ResponsiblityMasterDto)
        {
            var objResponsiblityMasterDto = _mapper.Map<ResponsiblityArchMapping>(obj_ResponsiblityMasterDto);
            var result = await _Responsblity_DL.CreateResponsiblityArchMapping(objResponsiblityMasterDto);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;

        }

        public List<ResponsiblityArchMappingDto> ResponsiblityArchMappingList()
        {
            List<ResponsiblityArchMapping> ResponsiblityMasterfromdb = _Responsblity_DL.ResponsiblityArchMappingList();
            List<ResponsiblityArchMappingDto> responsiblityMasterDtos = _mapper.Map<List<ResponsiblityArchMappingDto>>(ResponsiblityMasterfromdb);
            
            for(int i=0; i<responsiblityMasterDtos.Count; i++)
            {
                responsiblityMasterDtos[i].BranchName = ResponsiblityMasterfromdb[i].BranchNamesStr;
                responsiblityMasterDtos[i].DepartmentName = ResponsiblityMasterfromdb[i].DepartmentNamesStr;
                responsiblityMasterDtos[i].DesignationName = ResponsiblityMasterfromdb[i].DesignationNamesStr;
            }
            return responsiblityMasterDtos;
        }

        public async Task<ResponsiblityArchMappingDto> ResponsiblityArchMappingById(Guid ResponsiblityArchMappingID)
        {
            var ResponsblityByIdDto = await _Responsblity_DL.ResponsiblityArchMappingById(ResponsiblityArchMappingID);
            ResponsiblityArchMappingDto bonusParameterDto = _mapper.Map<ResponsiblityArchMappingDto>(ResponsblityByIdDto);
            return bonusParameterDto;
        }

        public async Task<ResponsiblityResponseDto> ResponsiblityArchMappingUpdate(ResponsiblityArchMappingDto ResponsblityByIdDto)
        {
            ResponsiblityArchMapping responsiblityMaster = _mapper.Map<ResponsiblityArchMapping>(ResponsblityByIdDto);

            var result = await _Responsblity_DL.ResponsiblityArchMappingUpdate(responsiblityMaster);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;
        }

        public async Task<bool> DeleteResponsiblityArchMapping(Guid ResponsiblityArchMappingID)
        {
            var BonusToDelet = await _Responsblity_DL.DeleteResponsiblityArchMapping(ResponsiblityArchMappingID);
            return BonusToDelet != null;
        }

        //........................................x.................................................x..........................................x.........................................x
        public async Task<ResponsiblityResponseDto> CreateEmployeeResponsblityMapping(EmployeeResponsblityMappingDto obj_ResponsiblityMasterDto)
        {
            var objResponsiblityMasterDto = _mapper.Map<EmployeeResponsblityMapping>(obj_ResponsiblityMasterDto);
            var result = await _Responsblity_DL.CreateEmployeeResponsblityMapping(objResponsiblityMasterDto);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;

        }

        public List<EmployeeResponsblityMappingDto> EmployeeResponsblityMappingList()
        {
            List<EmployeeResponsblityMapping> ResponsiblityMasterfromdb = _Responsblity_DL.EmployeeResponsblityMappingList();
            List<EmployeeResponsblityMappingDto> responsiblityMasterDtos = _mapper.Map<List<EmployeeResponsblityMappingDto>>(ResponsiblityMasterfromdb);
            return responsiblityMasterDtos;
        }

        public async Task<EmployeeResponsblityMappingDto> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID)
        {
            var ResponsblityByIdDto = await _Responsblity_DL.EmployeeResponsblityMappingById(EmployeeResponsblityMappingID);
            EmployeeResponsblityMappingDto bonusParameterDto = _mapper.Map<EmployeeResponsblityMappingDto>(ResponsblityByIdDto);
            return bonusParameterDto;
        }

        public async Task<ResponsiblityResponseDto> EmployeeResponsblityMappingUpdate(EmployeeResponsblityMappingDto ResponsblityByIdDto)
        {
            EmployeeResponsblityMapping responsiblityMaster = _mapper.Map<EmployeeResponsblityMapping>(ResponsblityByIdDto);

            var result = await _Responsblity_DL.EmployeeResponsblityMappingUpdate(responsiblityMaster);
            ResponsiblityResponseDto responsiblityResponseDto = new ResponsiblityResponseDto();
            if (result != null)
            {
                responsiblityResponseDto.IsSuccessfulResponsiblity = true;
            }
            else
            {
                responsiblityResponseDto.Errors = new List<string>();
            }
            return responsiblityResponseDto;
        }

        public async Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID)
        {
            var BonusToDelet = await _Responsblity_DL.DeleteEmployeeResponsblityMapping(EmployeeResponsblityMappingID);
            return BonusToDelet != null;
        }
    }
}
