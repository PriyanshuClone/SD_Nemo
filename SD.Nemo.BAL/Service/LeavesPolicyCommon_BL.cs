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
    public class LeavesPolicyCommon_BL : ILeavesPolicyCommon_BL
    {
        public readonly ILeavesPolicy_DL _leavesPolicy_DL;
        public readonly ILeavesType_DL _leavesType_DL;
        public readonly IMapper _mapper;

        public LeavesPolicyCommon_BL(ILeavesPolicy_DL leavesPolicy_DL, ILeavesType_DL leavesType_DL, IMapper mapper)
        {
            _leavesPolicy_DL = leavesPolicy_DL;
            _leavesType_DL = leavesType_DL;
            _mapper = mapper;
        }
        public async Task<LeavesPolicyCommonResponseDto> CreateLeavesPolicyCommon(LeavesPolicyCommonRequestDto leavesPolicyCommon)
        {
            var tblLeavesType = _mapper.Map<LeavesType>(leavesPolicyCommon);
            var tblLeavesPolicy = _mapper.Map<LeavesPolicy>(leavesPolicyCommon);

            var result1 = await _leavesType_DL.CreateLeavesType(tblLeavesType);
            var result2 = await _leavesPolicy_DL.CreateLeavesPolicy(tblLeavesPolicy);

            LeavesPolicyCommonResponseDto leavesPolicyCommonResponseDto = new LeavesPolicyCommonResponseDto();
            if (result1 != null && result2 != null)
            {
                leavesPolicyCommonResponseDto.IsSuccessfulLeavesPolicy = true;
                leavesPolicyCommonResponseDto.IsSuccessfulLeavesType = true;
            }
            else
            {
                leavesPolicyCommonResponseDto.Errors = new List<string>();
            }
            return leavesPolicyCommonResponseDto;
        }

        public Task<bool> DeleteLeavesPolicyCommon(Guid leavesPolicyId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavesPolicyCommonRequestDto> LeavesPolicyCommonById(Guid leavesPolicyId)
        {
            throw new NotImplementedException();
        }

        public List<LeavesPolicyCommonRequestDto> LeavesPolicyCommonList()
        {
            throw new NotImplementedException();
        }

        public Task<LeavesPolicyCommonResponseDto> LeavesPolicyCommonUpdate(LeavesPolicyCommonRequestDto leavesPolicy)
        {
            throw new NotImplementedException();
        }
    }
}
