using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class EmployeeNomineeType_DL : IEmployeeNomineeType_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public EmployeeNomineeType_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<EmployeeNomineeType> CreateEmployeeNomineeCommon(EmployeeNomineeType employeeNomineeType)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeNomineeType);
            _SD_NemoDbContext.SaveChanges();
            return employeeNomineeType;
        }





        //EmployeeNomineeType......x.....................x........................x......................x....................x......................x


        public async Task<EmployeeNomineeType> CreateEmployeeNomineeTypeDto(EmployeeNomineeType employeeNomineeType)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeNomineeType);
            _SD_NemoDbContext.SaveChanges();
            return employeeNomineeType;
        }

        public List<EmployeeNomineeType> EmployeeNomineeTypeList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeNomineeTypes.ToList();
        }

        public async Task<EmployeeNomineeType> EmployeeNomineeTypeById(Guid guidEmployeeNomineeTypeById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeNomineeType = await _SD_NemoDbContext.EmployeeNomineeTypes.FindAsync(guidEmployeeNomineeTypeById);

            return employeeNomineeType;

        }
        public async Task<EmployeeNomineeType> EmployeeNomineeTypeUpdate(EmployeeNomineeType employeeNomineeType)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeNomineeType).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeNomineeType;
        }

        public async Task<bool> DeleteEmployeeNomineeType(Guid guidEmployeeNomineeTypeById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeNomineeTypeToDelet = await _SD_NemoDbContext.EmployeeNomineeTypes.FirstOrDefaultAsync(x => x.EmployeeNomineeTypeId == guidEmployeeNomineeTypeById);
            var result = _SD_NemoDbContext.EmployeeNomineeTypes.Remove(employeeNomineeTypeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
