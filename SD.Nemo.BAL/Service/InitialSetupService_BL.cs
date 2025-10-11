using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class InitialSetupService_BL: IInitialSetupService_BL
    {
        private readonly IInitialSetupRepository_DL _repo;
        public InitialSetupService_BL(IInitialSetupRepository_DL repo) { _repo = repo; }

        public async Task<InitialSetupStatusDto> GetStatus(Guid CompanyBranchId)
        {
            var status = await _repo.GetStatusAsync(CompanyBranchId);
            if (status == null)
                return null;
            return new InitialSetupStatusDto
            {
                InitialSetupStatusID = status.InitialSetupStatusID,
                CompanyBranchId = status.CompanyBranchId,
                IsSetupComplete = status.IsSetupComplete,
                CompletedOn = status.CompletedOn,
                LastUpdated = status.LastUpdated,
                UpdatedBy = status.UpdatedBy
            };
        }

        public async Task<List<InitialSetupStepDto>> GetSteps(Guid CompanyBranchId)
        {
            var steps = await _repo.GetStepsAsync(CompanyBranchId);
            return steps.Select(x => new InitialSetupStepDto
            {
                SetupStepId = x.SetupStepId,
                CompanyBranchId = x.CompanyBranchId,
                StepName = x.StepName,
                IsCompleted = x.IsCompleted,
                CompletedOn = x.CompletedOn,
                LastUpdated = x.LastUpdated,
                UpdatedBy = x.UpdatedBy
            }).ToList();
        }

        public async Task UpdateStatus(InitialSetupStatusDto statusDto)
        {
            var entity = new InitialSetupStatus
            {
                CompanyBranchId = statusDto.CompanyBranchId,
                IsSetupComplete = statusDto.IsSetupComplete,
                CompletedOn = statusDto.CompletedOn,
                LastUpdated = statusDto.LastUpdated,
                UpdatedBy = statusDto.UpdatedBy
            };
            await _repo.AddOrUpdateStatusAsync(entity);
            await _repo.SaveAsync();
        }

        public async Task UpdateStep(InitialSetupStepDto stepDto)
        {
            var entity = new InitialSetupStep
            {
                SetupStepId = stepDto.SetupStepId,
                CompanyBranchId = stepDto.CompanyBranchId,
                StepName = stepDto.StepName,
                IsCompleted = stepDto.IsCompleted,
                CompletedOn = stepDto.CompletedOn,
                LastUpdated = stepDto.LastUpdated,
                UpdatedBy = stepDto.UpdatedBy
            };
            await _repo.AddOrUpdateStepAsync(entity);
            await _repo.SaveAsync();
        }

    }
}
