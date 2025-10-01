using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.DAL.Repositories
{
    public class InitialSetupRepository_DL: IInitialSetupRepository_DL
    {
        private readonly SD_NemoDbContext _context;
        public InitialSetupRepository_DL(SD_NemoDbContext context) { _context = context; }

        public async Task<InitialSetupStatus> GetStatusAsync(Guid CompanyBranchId) =>
            await _context.InitialSetupStatuses.Where(x => x.CompanyBranchId == CompanyBranchId).FirstOrDefaultAsync();

        public async Task<List<InitialSetupStep>> GetStepsAsync(Guid CompanyBranchId) =>
            await _context.InitialSetupSteps.Where(x => x.CompanyBranchId == CompanyBranchId).ToListAsync();

        public async Task AddOrUpdateStatusAsync(InitialSetupStatus status)
        {
            _context.InitialSetupStatuses.Update(status);
            await Task.CompletedTask;
        }

        public async Task AddOrUpdateStepAsync(InitialSetupStep step)
        {
            _context.InitialSetupSteps.Update(step);
            await Task.CompletedTask;
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
