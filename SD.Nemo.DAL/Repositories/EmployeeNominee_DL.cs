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
    public class EmployeeNominee_DL : IEmployeeNominee_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public EmployeeNominee_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<EmployeeNominee> CreateEmployeeNomineeCommon(EmployeeNominee employeeNominee)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeNominee);
            _SD_NemoDbContext.SaveChanges();
            return employeeNominee;
        }

      
       /// EmployeeNominee...............x...................x.......................x.....................x........................x..................x
      

        public async Task<EmployeeNominee> CreateEmployeeNominee(EmployeeNominee employeeNominee)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeNominee);
            _SD_NemoDbContext.SaveChanges();
            return employeeNominee;
        }

        public List<EmployeeNominee> EmployeeNomineeList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeNominees.Include(C => C.EmployeeFamilyDetail).Include(Cb => Cb.EmployeeNomineeType).ToList();
        }

        public async Task<EmployeeNominee> EmployeeNomineeById(Guid guidEmployeeNomineeById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EemployeeNominee = await _SD_NemoDbContext.EmployeeNominees.FindAsync(guidEmployeeNomineeById);

            return EemployeeNominee;

        }



        public async Task<List<EmployeeNominee>> EmployeeNomineeByemployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeNominees = await _SD_NemoDbContext.EmployeeNominees
                .Where(e => e.EmployeeId == EmployeeId)
                .Include(e => e.EmployeeFamilyDetail) 
                .Include(e => e.EmployeeNomineeType) .ToListAsync();         
            return employeeNominees;
        }






        public async Task<EmployeeNominee> EmployeeNomineeUpdate(EmployeeNominee employeeNominee)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeNominee).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeNominee;
        }

        public async Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeNomineeToDelet = await _SD_NemoDbContext.EmployeeNominees.FirstOrDefaultAsync(x => x.EmployeeNomineeId == guidEmployeeNomineeById);
            var result = _SD_NemoDbContext.EmployeeNominees.Remove(employeeNomineeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
