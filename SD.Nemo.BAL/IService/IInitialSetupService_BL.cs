using SD.Nemo.BAL.DtoModels;

namespace SD.Nemo.BAL.IService
{
    public interface IInitialSetupService_BL
    {
        Task<InitialSetupStatusDto> GetStatus(Guid CompanyBranchId);
        Task<List<InitialSetupStepDto>> GetSteps(Guid CompanyBranchId);
        Task UpdateStatus(InitialSetupStatusDto statusDto);
        Task UpdateStep(InitialSetupStepDto stepDto);
    }
}
