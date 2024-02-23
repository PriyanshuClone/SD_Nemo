using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILeaves_BL
    {
        // LeavesPolicy
        List<LeavesPolicyRequestDto> LeavesPolicyList();

        Task<LeavesPolicyRequestDto> LeavesPolicyById(Guid leavesPolicyId);

        Task<LeavesPolicyResponseDto> LeavesPolicyUpdate(LeavesPolicyRequestDto leavesPolicy);

        Task<bool> DeleteLeavesPolicy(Guid leavesPolicyId);

        // LeavesType

        List<LeavesTypeRequestDto> LeavesTypeList();

        Task<LeavesTypeRequestDto> LeavesTypeById(Guid leavesTypeId);

        Task<LeavesTypeResponseDto> LeavesTypeUpdate(LeavesTypeRequestDto leavesType);

        Task<bool> DeleteLeavesType(Guid leavesTypeId);
    }
}
