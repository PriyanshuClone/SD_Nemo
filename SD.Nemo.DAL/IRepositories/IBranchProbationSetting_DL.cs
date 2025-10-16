using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IBranchProbationSetting_DL
    {
        Task<IEnumerable<BranchProbationSetting>> GetAllBranchProbationSettingAsync();
        Task<BranchProbationSetting?> GetBranchProbationSettingByIdAsync(Guid id);
        Task<BranchProbationSetting> AddBranchProbationSettingAsync(BranchProbationSetting entity);
        Task<BranchProbationSetting> UpdateBranchProbationSettingAsync(BranchProbationSetting entity);
        Task<bool> DeleteBranchProbationSettingAsync(Guid id);
    }
}
