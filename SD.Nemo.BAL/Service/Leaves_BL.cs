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
    public class Leaves_BL: ILeaves_BL
    {
        public readonly ILeaves_DL _leaves_DL;
        public readonly IMapper _mapper;

        public Leaves_BL(ILeaves_DL leaves_DL, IMapper mapper)
        {
            _leaves_DL = leaves_DL;
            _mapper = mapper;
        }
        // LeavesType


        public List<LeavesTypeRequestDto> LeavesTypeList()
        {
            List<LeavesType> LeavesTypefromdb = _leaves_DL.LeavesTypeList();
            List<LeavesTypeRequestDto> leavesTypeRequestDto = _mapper.Map<List<LeavesTypeRequestDto>>(LeavesTypefromdb);
            return leavesTypeRequestDto;
        }

        public async Task<LeavesTypeRequestDto> LeavesTypeById(Guid leavesTypeId)
        {
            var leavesTyperequest = await _leaves_DL.LeavesTypeById(leavesTypeId);
            LeavesTypeRequestDto leavesTypeRequestDto = _mapper.Map<LeavesTypeRequestDto>(leavesTyperequest);
            return leavesTypeRequestDto;
        }

        public async Task<LeavesTypeResponseDto> LeavesTypeUpdate(LeavesTypeRequestDto leavesType)
        {
            LeavesType tblLeavesType = _mapper.Map<LeavesType>(leavesType);

            var result = await _leaves_DL.LeavesTypeUpdate(tblLeavesType);
            LeavesTypeResponseDto leavesTypeResponseDto = new LeavesTypeResponseDto();
            if (result != null)
            {
                leavesTypeResponseDto.IsSuccessfulLeavesType = true;
            }
            else
            {
                leavesTypeResponseDto.Errors = new List<string>();
            }
            return leavesTypeResponseDto;
        }

        public async Task<bool> DeleteLeavesType(Guid leavesTypeId)
        {
            var LeavesTypeToDelete = await _leaves_DL.DeleteLeavesType(leavesTypeId);
            return LeavesTypeToDelete != null;
        }


        // LeavesPolicy


        public List<LeavesPolicyRequestDto> LeavesPolicyList()
        {
            List<LeavesPolicy> LeavesPolicyfromdb = _leaves_DL.LeavesPolicyList();
            List<LeavesPolicyRequestDto> leavesPolicyRequestDto = _mapper.Map<List<LeavesPolicyRequestDto>>(LeavesPolicyfromdb);
            return leavesPolicyRequestDto;
        }

        public async Task<LeavesPolicyRequestDto> LeavesPolicyById(Guid leavesPolicyId)
        {
            var leavesPolicyrequest = await _leaves_DL.LeavesPolicyById(leavesPolicyId);
            LeavesPolicyRequestDto leavesPolicyRequestDto = _mapper.Map<LeavesPolicyRequestDto>(leavesPolicyrequest);
            return leavesPolicyRequestDto;
        }

        public async Task<LeavesPolicyResponseDto> LeavesPolicyUpdate(LeavesPolicyRequestDto leavesPolicy)
        {
            LeavesPolicy tblLeavesPolicy = _mapper.Map<LeavesPolicy>(leavesPolicy);

            var result = await _leaves_DL.LeavesPolicyUpdate(tblLeavesPolicy);
            LeavesPolicyResponseDto leavesPolicyResponseDto = new LeavesPolicyResponseDto();
            if (result != null)
            {
                leavesPolicyResponseDto.IsSuccessfulLeavesPolicy = true;
            }
            else
            {
                leavesPolicyResponseDto.Errors = new List<string>();
            }
            return leavesPolicyResponseDto;
        }

        public async Task<bool> DeleteLeavesPolicy(Guid leavesPolicyId)
        {
            var LeavesPolicyToDelete = await _leaves_DL.DeleteLeavesPolicy(leavesPolicyId);
            return LeavesPolicyToDelete != null;
        }
    }
}
