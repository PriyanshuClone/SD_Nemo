using SD.Nemo.DAL.Models;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IInitialSetupRepository_DL
    {
        Task<InitialSetupStatus> GetStatusAsync(Guid CompanyBranchId);
        Task<List<InitialSetupStep>> GetStepsAsync(Guid CompanyBranchId);
        Task AddOrUpdateStatusAsync(InitialSetupStatus status);
        Task AddOrUpdateStepAsync(InitialSetupStep step);
        Task SaveAsync();
    }
}
