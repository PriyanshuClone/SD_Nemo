using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ILeaves_DL
    {
        // Leave Policy

        Task<LeavesPolicy> CreateLeavesPolicy(LeavesPolicy leavesPolicy);

        List<LeavesPolicy> LeavesPolicyList();

        Task<LeavesPolicy> LeavesPolicyById(Guid leavesPolicyId);

        Task<LeavesPolicy> LeavesPolicyUpdate(LeavesPolicy leavesPolicy);

        Task<bool> DeleteLeavesPolicy(Guid leavesPolicyId);

        // Leave Type

        Task<LeavesType> CreateLeavesType(LeavesType leavesType);

        List<LeavesType> LeavesTypeList();

        Task<LeavesType> LeavesTypeById(Guid leavesTypeId);

        Task<LeavesType> LeavesTypeUpdate(LeavesType leavesType);

        Task<bool> DeleteLeavesType(Guid leavesTypeId);
    }
}
