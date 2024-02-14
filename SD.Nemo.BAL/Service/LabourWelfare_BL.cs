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
    public class LabourWelfare_BL : ILabourWelfare_BL
    {
        private readonly ILabourWelfare_DL _LabourWelfare_DL;
        private readonly IMapper _mapper;


        public LabourWelfare_BL(ILabourWelfare_DL LabourWelfare_DL, IMapper mapper)
        {
            _LabourWelfare_DL = LabourWelfare_DL;
            _mapper = mapper;
        }

        public async Task<LabourWelfareResponse> CreateLabourWelfare(LabourWelfareDto obj_LabourWelfareDto)
        {
            var labourWelfare = _mapper.Map<LabourWelfare>(obj_LabourWelfareDto);
            var result = await _LabourWelfare_DL.CreateLabourWelfare(labourWelfare);
            LabourWelfareResponse labourWelfareResponse = new LabourWelfareResponse();
            if (result != null)
            {
                labourWelfareResponse.IsSuccessfulLabourWelfare = true;
            }
            else
            {
                labourWelfareResponse.Errors = new List<string>();
            }
            return labourWelfareResponse;

          
        }

        public List<LabourWelfarefieldResponseDto> LabourWelfareList()
        {
            List<LabourWelfare> LabourWelfarefromdb = _LabourWelfare_DL.LabourWelfareList();
            List<LabourWelfarefieldResponseDto> labourWelfarefieldResponseDtos = _mapper.Map<List<LabourWelfarefieldResponseDto>>(LabourWelfarefromdb);
            return labourWelfarefieldResponseDtos;
        }

        public async Task<LabourWelfareDto> LabourWelfareById(Guid guidLabourWelfareId)
        {
            var LabourWelfarerequest = await _LabourWelfare_DL.LabourWelfareById(guidLabourWelfareId);
            LabourWelfareDto labourWelfareDto = _mapper.Map<LabourWelfareDto>(LabourWelfarerequest);
            return labourWelfareDto;
        }

        public async Task<LabourWelfareResponse> LabourWelfareUpdate(LabourWelfareDto labourWelfareDto)
        {
            LabourWelfare labourWelfare = _mapper.Map<LabourWelfare>(labourWelfareDto);

            var result = await _LabourWelfare_DL.LabourWelfareUpdate(labourWelfare);
            LabourWelfareResponse labourWelfareResponse = new LabourWelfareResponse();
            if (result != null)
            {
                labourWelfareResponse.IsSuccessfulLabourWelfare = true;
            }
            else
            {
                labourWelfareResponse.Errors = new List<string>();
            }
            return labourWelfareResponse;
        }

        public async Task<bool> DeleteLabourWelfare(Guid guidLabourWelfareId)
        {
            var labourWelfareToDelet = await _LabourWelfare_DL.DeleteLabourWelfare(guidLabourWelfareId);
            return labourWelfareToDelet != null;

           
        }
    }
}
