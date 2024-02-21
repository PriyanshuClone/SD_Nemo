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

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeGratuity_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<EmployeeGratuity> CreateEmployeeGratuity(EmployeeGratuity employeeGratuity)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeGratuity);
            _SD_NemoDbContext.SaveChanges();
            return employeeGratuity;
        }

        public List<EmployeeGratuity> EmployeeGratuityList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeGratuities.ToList();
        }

        public async Task<EmployeeGratuity> EmployeeGratuityById(Guid guidEmployeeGratuityId)
        {

            var employeeGratuity = await _SD_NemoDbContext.EmployeeGratuities.FindAsync(guidEmployeeGratuityId);
          
            return employeeGratuity;

        }
        public async Task<EmployeeGratuity> EmployeeGratuityUpdate(EmployeeGratuity employeeGratuity)
        {
            _SD_NemoDbContext.Entry(employeeGratuity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeGratuity;
        }

        public async Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId)
        {
            var EmployeeGratuityToDelet = await _SD_NemoDbContext.EmployeeGratuities.FirstOrDefaultAsync(x => x.Id == guidEmployeeGratuityId);
            var result = _SD_NemoDbContext.EmployeeGratuities.Remove(EmployeeGratuityToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
