using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class EmployeeGratuity_DL : IEmployeeGratuity_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public EmployeeGratuity_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<EmployeeGratuity> CreateEmployeeGratuity(EmployeeGratuity employeeGratuity)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeGratuity);
            _SD_NemoDbContext.SaveChanges();
            return employeeGratuity;
        }

        public List<EmployeeGratuity> EmployeeGratuityList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeGratuities.ToList();
        }

        public async Task<EmployeeGratuity> EmployeeGratuityById(Guid guidEmployeeGratuityId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeGratuity = await _SD_NemoDbContext.EmployeeGratuities.FindAsync(guidEmployeeGratuityId);
          
            return employeeGratuity;

        }
        public async Task<EmployeeGratuity> EmployeeGratuityUpdate(EmployeeGratuity employeeGratuity)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeGratuity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeGratuity;
        }

        public async Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeGratuityToDelet = await _SD_NemoDbContext.EmployeeGratuities.FirstOrDefaultAsync(x => x.Id == guidEmployeeGratuityId);
            var result = _SD_NemoDbContext.EmployeeGratuities.Remove(EmployeeGratuityToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
