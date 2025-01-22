using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<CompanyGroup_BL> _logger;

        public CompanyGroup_BL(ICompanyGroup_DL CompanyGroup_DL, IMapper mapper, ILogger<CompanyGroup_BL> logger)
        {
            _CompanyGroup_DL = CompanyGroup_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CompanyGroupResponse> CreateCompanyGroup(CompanyGroupDto obj_CompanyGroupDto)
        {
            _logger.LogInformation("CreateCompanyGroup BAL method called with request: {@Request}", obj_CompanyGroupDto);

            CompanyGroupResponse companyGroupResponse = new CompanyGroupResponse();
            try
            {
                var companyGroup = _mapper.Map<CompanyGroup>(obj_CompanyGroupDto);

                _logger.LogInformation("Calling DAL to create company group.");
                var result = await _CompanyGroup_DL.CreateCompanyGroup(companyGroup);

                if (result != null)
                {
                    _logger.LogInformation("Company group successfully created in DAL with details: {@Result}", result);
                    companyGroupResponse.IsSuccessfulCompanyGroup = true;
                }
                else
                {
                    _logger.LogError("DAL returned null; company group creation failed.");
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("An exception occurred in CreateCompanyGroup BAL method: {Error}", ex.Message);
                companyGroupResponse.IsSuccessfulCompanyGroup = false;
                companyGroupResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            _logger.LogInformation("Returning response from BAL: {@Response}", companyGroupResponse);

            return companyGroupResponse;
        }

        public List<CompanyGroupDto> CompanyGroupList()
        {
            _logger.LogInformation("CompanyGroupList BAL method start here.." );

            List<CompanyGroup> CompanyGroupfromdb = _CompanyGroup_DL.CompanyGroupList();
            _logger.LogInformation("Data fetched from DAL successfully. Data: {@CompanyGroupfromdb}", CompanyGroupfromdb);

            List<CompanyGroupDto> companyGroupDtos = _mapper.Map<List<CompanyGroupDto>>(CompanyGroupfromdb);

            _logger.LogInformation("Mapping to DTO completed successfully. Response: {@CompanyGroupDtos}", companyGroupDtos);
            return companyGroupDtos;
        }

        public async Task<CompanyGroupDto> CompanyGroupById(Guid guidCompanyGroupId)
        {
            _logger.LogInformation("CompanyGroupById BAL method start here..{guidCompanyGroupId}", guidCompanyGroupId);


            var companyGroupDto = await _CompanyGroup_DL.CompanyGroupById(guidCompanyGroupId);
            _logger.LogInformation("Data fetched from DAL successfully. Data: {@companyGroupDto}", companyGroupDto);

            CompanyGroupDto companyGroupDto1 = _mapper.Map<CompanyGroupDto>(companyGroupDto);

            _logger.LogInformation(" end here completed successfully. Response: {@companyGroupDto1}", companyGroupDto1);

            return companyGroupDto1;
        }

        public async Task<CompanyGroupResponse> CompanyGroupUpdate(CompanyGroupDto companyGroupDto)
        {
            _logger.LogInformation("CompanyGroupUpdate BAl method start here {companyGroupDto}", companyGroupDto);
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            CompanyGroup companyGroup = _mapper.Map<CompanyGroup>(companyGroupDto);

            _logger.LogInformation("CompanyGroupUpdate in DAl start here ..");
            var result = await _CompanyGroup_DL.CompanyGroupUpdate(companyGroup);

            CompanyGroupResponse companyGroupResponse = new CompanyGroupResponse();
            if (result != null)
            {
                companyGroupResponse.IsSuccessfulCompanyGroup = true;
            }
            else
            {
                _logger.LogError("failed to fetch data{result}", result);
                companyGroupResponse.Errors = new List<string>();
            }
            _logger.LogInformation("CompanyGroupUpdate BAl method end here {@companyGroupResponse}", companyGroupResponse);
            return companyGroupResponse;
        }

        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            _logger.LogInformation("DeleteCompanyGroup in BAl start here..{guidCompanyGroupId}", guidCompanyGroupId);

            _logger.LogInformation("DeleteCompanyGroup  called in BAl method..");
            var CompanyGroupToDelet = await _CompanyGroup_DL.DeleteCompanyGroup(guidCompanyGroupId);


            _logger.LogInformation("DeleteCompanyGroup in BAl end here..{CompanyGroupToDelet}", CompanyGroupToDelet);
            return CompanyGroupToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }



    }
}
