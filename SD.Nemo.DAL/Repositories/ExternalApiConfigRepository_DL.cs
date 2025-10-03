using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class ExternalApiConfigRepository_DL : IExternalApiConfigRepository_DL
    {
        private readonly SD_NemoDbContext _dbContext;

        public ExternalApiConfigRepository_DL(SD_NemoDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ExternalApiConfig?> GetByNameAsync(int name)
        {
            return await _dbContext.ExternalApiConfigs
                .FirstOrDefaultAsync(x => x.Status == name);
        }

        public async Task InsertAsync(ExternalApiConfig config)
        {
            _dbContext.ExternalApiConfigs.Add(config);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(ExternalApiConfig entity)
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbContext.ExternalApiConfigs.FindAsync(id);
            if (entity != null)
            {
                _dbContext.ExternalApiConfigs.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<ExternalApiConfig?> GetByIdAsync(Guid id)
        {
            return await _dbContext.ExternalApiConfigs.FirstOrDefaultAsync(x => x.ExternalApiConfigID == id);
        }

    }
}
