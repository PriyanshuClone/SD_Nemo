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
    public class CompanyGroup_BL : ICompanyGroup_BL
    {


        private readonly ICompanyGroup_DL _CompanyGroup_DL;
        private readonly IMapper _mapper;


        public CompanyGroup_BL(ICompanyGroup_DL CompanyGroup_DL, IMapper mapper)
        {
            _CompanyGroup_DL = CompanyGroup_DL;
            _mapper = mapper;
        }

        public async Task<CompanyGroupResponse> CreateCompanyGroup(CompanyGroupDto obj_CompanyGroupDto)
        {
            CompanyGroupResponse companyGroupResponse = new CompanyGroupResponse();
            try
            {
                var companyGroup = _mapper.Map<CompanyGroup>(obj_CompanyGroupDto);
                var result = await _CompanyGroup_DL.CreateCompanyGroup(companyGroup);

                if (result != null)
                {
                    companyGroupResponse.IsSuccessfulCompanyGroup = true;
                }


            }
            catch (Exception ex)
            {
                companyGroupResponse.IsSuccessfulCompanyGroup = false;
                companyGroupResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return companyGroupResponse;
        }

        public List<CompanyGroupDto> CompanyGroupList()
        {
            List<CompanyGroup> CompanyGroupfromdb = _CompanyGroup_DL.CompanyGroupList();
            List<CompanyGroupDto> companyGroupDtos = _mapper.Map<List<CompanyGroupDto>>(CompanyGroupfromdb);
            return companyGroupDtos;
        }

        public async Task<CompanyGroupDto> CompanyGroupById(Guid guidCompanyGroupId)
        {
            var companyGroupDto = await _CompanyGroup_DL.CompanyGroupById(guidCompanyGroupId);
            CompanyGroupDto companyGroupDto1 = _mapper.Map<CompanyGroupDto>(companyGroupDto);
            return companyGroupDto1;
        }

        public async Task<CompanyGroupResponse> CompanyGroupUpdate(CompanyGroupDto companyGroupDto)
        {
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            CompanyGroup companyGroup = _mapper.Map<CompanyGroup>(companyGroupDto);

            var result = await _CompanyGroup_DL.CompanyGroupUpdate(companyGroup);
            CompanyGroupResponse companyGroupResponse = new CompanyGroupResponse();
            if (result != null)
            {
                companyGroupResponse.IsSuccessfulCompanyGroup = true;
            }
            else
            {
                companyGroupResponse.Errors = new List<string>();
            }
            return companyGroupResponse;
        }

        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            var CompanyGroupToDelet = await _CompanyGroup_DL.DeleteCompanyGroup(guidCompanyGroupId);
            return CompanyGroupToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }



    }
}
