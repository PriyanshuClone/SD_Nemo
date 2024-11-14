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
    public class ItPreviousEmployment_BL : IItPreviousEmployment_BL
    {
        private readonly IItPreviousEmployment_DL _ItPreviousEmployment_DL;
        private readonly IMapper _mapper;


        public ItPreviousEmployment_BL(IItPreviousEmployment_DL ItPreviousEmployment_DL, IMapper mapper)
        {
            _ItPreviousEmployment_DL = ItPreviousEmployment_DL;
            _mapper = mapper;
        }

        public async Task<ItPreviousEmploymentResponse> CreateItPreviousEmployment(ItPreviousEmploymentDto obj_ItPreviousEmploymentDto)
        {
            var itPreviousEmployment = _mapper.Map<ItPreviousEmployment>(obj_ItPreviousEmploymentDto);
            var result = await _ItPreviousEmployment_DL.CreateItPreviousEmployment(itPreviousEmployment);
            ItPreviousEmploymentResponse itPreviousEmploymentResponse = new ItPreviousEmploymentResponse();
            if (result != null)
            {
                itPreviousEmploymentResponse.IsSuccessfulItPreviousEmployment = true;
            }
            else
            {
                itPreviousEmploymentResponse.Errors = new List<string>();
            }
            return itPreviousEmploymentResponse;

        }

        public List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentList()
        {
            List<ItPreviousEmployment> itPreviousEmploymentfromdb = _ItPreviousEmployment_DL.ItPreviousEmploymentList();
            List<ItPreviousEmploymentFieldResponse> itPreviousEmploymentFieldResponses = _mapper.Map<List<ItPreviousEmploymentFieldResponse>>(itPreviousEmploymentfromdb);
            return itPreviousEmploymentFieldResponses;
        }


        public List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentListByEmployeeId(Guid EmployeeId)
        {
            List<ItPreviousEmployment> ItPreviousEmploymentFromdb = _ItPreviousEmployment_DL.ItPreviousEmploymentListByEmployeeId(EmployeeId);
            List<ItPreviousEmploymentFieldResponse> itPreviousEmploymentFieldResponses = _mapper.Map<List<ItPreviousEmploymentFieldResponse>>(ItPreviousEmploymentFromdb);
            return itPreviousEmploymentFieldResponses;
        }


        public async Task<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentById(Guid guidItPreviousEmployment)
        {
            var itPreviousEmploymentDtorequest = await _ItPreviousEmployment_DL.ItPreviousEmploymentById(guidItPreviousEmployment);
            ItPreviousEmploymentFieldResponse itPreviousEmploymentField = _mapper.Map<ItPreviousEmploymentFieldResponse>(itPreviousEmploymentDtorequest);
            return itPreviousEmploymentField;
        }

        public async Task<ItPreviousEmploymentResponse> ItPreviousEmploymentUpdate(ItPreviousEmploymentDto itPreviousEmploymentDto)
        {
            ItPreviousEmployment itPreviousEmployment = _mapper.Map<ItPreviousEmployment>(itPreviousEmploymentDto);

            var result = await _ItPreviousEmployment_DL.ItPreviousEmploymentUpdate(itPreviousEmployment);
            ItPreviousEmploymentResponse itPreviousEmploymentResponse = new ItPreviousEmploymentResponse();
            if (result != null)
            {
                itPreviousEmploymentResponse.IsSuccessfulItPreviousEmployment = true;
            }
            else
            {
                itPreviousEmploymentResponse.Errors = new List<string>();
            }
            return itPreviousEmploymentResponse;
        }

        public async Task<bool> DeleteItPreviousEmployment(Guid guidItPreviousEmployment)
        {
            var deleteitPreviousEmployment = await _ItPreviousEmployment_DL.DeleteItPreviousEmployment(guidItPreviousEmployment);
            return deleteitPreviousEmployment != null;

        }
    }
}
