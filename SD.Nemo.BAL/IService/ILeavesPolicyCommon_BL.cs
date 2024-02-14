using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILeavesPolicyCommon_BL
    {

        Task<LeavesPolicyCommonResponseDto> CreateLeavesPolicyCommon(LeavesPolicyCommonRequestDto leavesPolicy);

        List<LeavesPolicyCommonRequestDto> LeavesPolicyCommonList();

        Task<LeavesPolicyCommonRequestDto> LeavesPolicyCommonById(Guid leavesPolicyId);

        Task<LeavesPolicyCommonResponseDto> LeavesPolicyCommonUpdate(LeavesPolicyCommonRequestDto leavesPolicy);

        Task<bool> DeleteLeavesPolicyCommon(Guid leavesPolicyId);
    }
}
