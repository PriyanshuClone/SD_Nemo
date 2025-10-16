using SD.Nemo.BAL.DtoModels;

namespace SD.Nemo.BAL.IService
{
    public interface IBranchProbationSetting_BL
    {
        Task<IEnumerable<BranchProbationSettingDto>> GetAllBranchProbationSettingAsync();
        Task<BranchProbationSettingDto?> GetBranchProbationSettingByIdAsync(Guid id);
        Task<BranchProbationSettingDto> AddBranchProbationSettingAsync(BranchProbationSettingDto dto);
        Task<BranchProbationSettingDto> UpdateBranchProbationSettingAsync(BranchProbationSettingDto dto);
        Task<bool> DeleteBranchProbationSettingAsync(Guid id);
    }
}
