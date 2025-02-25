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

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeNominee_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<EmployeeNominee> CreateEmployeeNomineeCommon(EmployeeNominee employeeNominee)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeNominee);
            _SD_NemoDbContext.SaveChanges();
            return employeeNominee;
        }

      
       /// EmployeeNominee...............x...................x.......................x.....................x........................x..................x
      

        public async Task<EmployeeNominee> CreateEmployeeNominee(EmployeeNominee employeeNominee)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeNominee);
            _SD_NemoDbContext.SaveChanges();
            return employeeNominee;
        }

        public List<EmployeeNominee> EmployeeNomineeList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeNominees.Include(C => C.EmployeeFamilyDetail).Include(Cb => Cb.EmployeeNomineeType).ToList();
        }

        public async Task<EmployeeNominee> EmployeeNomineeById(Guid guidEmployeeNomineeById)
        {

            var EemployeeNominee = await _SD_NemoDbContext.EmployeeNominees.FindAsync(guidEmployeeNomineeById);

            return EemployeeNominee;

        }



        public async Task<List<EmployeeNominee>> EmployeeNomineeByemployeeId(Guid EmployeeId)
        {
            var employeeNominees = await _SD_NemoDbContext.EmployeeNominees
                .Where(e => e.EmployeeId == EmployeeId)
                .Include(e => e.EmployeeFamilyDetail) 
                .Include(e => e.EmployeeNomineeType) .ToListAsync();         
            return employeeNominees;
        }






        public async Task<EmployeeNominee> EmployeeNomineeUpdate(EmployeeNominee employeeNominee)
        {
            _SD_NemoDbContext.Entry(employeeNominee).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeNominee;
        }

        public async Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById)
        {
            var employeeNomineeToDelet = await _SD_NemoDbContext.EmployeeNominees.FirstOrDefaultAsync(x => x.EmployeeNomineeId == guidEmployeeNomineeById);
            var result = _SD_NemoDbContext.EmployeeNominees.Remove(employeeNomineeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
