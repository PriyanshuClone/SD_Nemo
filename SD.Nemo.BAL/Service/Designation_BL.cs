using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<Designation_BL> _logger;


        public Designation_BL(IDesignation_DL designation_DL, IMapper mapper , ILogger<Designation_BL> logger)
        {
            _Designation_DL = designation_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<DesignationResponseDto> CreateDesignation(DesignationDto obj_DesignationDto)
        {
            _logger.LogInformation("CreateDesignation in BAl start here with Request{DesignationDto}", obj_DesignationDto);
            var designation = _mapper.Map<Designation>(obj_DesignationDto);
            var result = await _Designation_DL.CreateDesignation(designation);
            DesignationResponseDto designationResponseDto = new DesignationResponseDto();
            if (result != null)
            {
                designationResponseDto.IsSuccessfulDesignation = true;
            }
            else
            {
                _logger.LogError("failed to create data {designationResponseDto.Errors}", designationResponseDto.Errors);
                designationResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CreateDesignation in BAl end here with Request{designationResponseDto}", designationResponseDto);
            return designationResponseDto;

        }



        public List<DesignationDto> DesignationList()
        {
            _logger.LogInformation("DesignationList in BAl start here..");
            List<Designation> Designationfromdb = _Designation_DL.DesignationList();
            List<DesignationDto> designationDto = _mapper.Map<List<DesignationDto>>(Designationfromdb);
            _logger.LogInformation("DesignationList in BAl end here with response{designationDto}", designationDto);

            return designationDto;
        }

        public async Task<DesignationDto> DesignationById(Guid guidDesignationId)
        {
            _logger.LogInformation("DesignationById in BL start here.with Request{guidDesignationId}", guidDesignationId);
            var Designationrequest = await _Designation_DL.DesignationById(guidDesignationId);
            DesignationDto designationDto = _mapper.Map<DesignationDto>(Designationrequest);
            _logger.LogInformation("DesignationById in BL end here.with Response{designationDto}", designationDto);

            return designationDto;
        }

        public async Task<DesignationResponseDto> DesignationUpdate(DesignationDto designationDto)
        {

            _logger.LogInformation("DesignationById in BL start here.with Request{designationDto}", designationDto);

            Designation designation = _mapper.Map<Designation>(designationDto);

            var result = await _Designation_DL.DesignationUpdate(designation);
            DesignationResponseDto designationResponseDto = new DesignationResponseDto();
            if (result != null)
            {
                designationResponseDto.IsSuccessfulDesignation = true;
            }
            else
            {
                _logger.LogError("failed to fetch update data{designationResponseDto.Errors}", designationResponseDto.Errors);
                designationResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("DesignationById in BL end here.with Request{designationResponseDto}", designationResponseDto);

            return designationResponseDto;
        }

        public async Task<bool> DeleteDesignation(Guid guidDesignationId)
        {
            _logger.LogInformation("DeleteDesignation in BAl start here with Request{guidDesignationId}", guidDesignationId);
            var DesignationToDelet = await _Designation_DL.DeleteDesignation(guidDesignationId);

            _logger.LogInformation("DeleteDesignation in BAl end here with Request{DesignationToDelet}", DesignationToDelet);

            return DesignationToDelet != null;

        }
    }
}
